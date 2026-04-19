using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using MiScadaWpf;

namespace OpcUa_Tank_Unity_Server
{
    public partial class MainWindow : Window
    {
        private bool updating = false;

        // ============================================================
        // VIEWMODEL + OPC SERVER
        // ============================================================
        private readonly MainViewModel _vm;
        private readonly OpcUaServerManager _opcServer;
        private readonly DispatcherTimer _opcSyncTimer;

        private readonly AlarmService _alarmService = new AlarmService();

        // ============================================================
        // RUTA + PROCESO SIMULADOR UNITY
        // ============================================================

        private string BasePath => AppDomain.CurrentDomain.BaseDirectory;

        private string rutaSimulador => Path.GetFullPath(
            Path.Combine(BasePath, @"..\..\..\..\SIMULADOR_UNITY")
        );

        private string exeSimulador => Path.Combine(rutaSimulador, "Water Tank Simulator.exe");

        private Process procesoUnity;

        public MainWindow()
        {
            InitializeComponent();

            // ============================================================
            // INICIALIZAR VIEWMODEL
            // ============================================================
            _vm = new MainViewModel();
            DataContext = _vm;

            // ============================================================
            // INICIALIZAR OPC UA
            // ============================================================
            _opcServer = new OpcUaServerManager();

            // IMPORTANTE:
            // El servidor OPC nuevo trabaja solo con PlantVariables.
            _opcServer.SetPlantVariables(_vm.Vars);

            // ============================================================
            // ARRANCAR OPC UA AL CARGAR LA VENTANA
            // ============================================================
            Loaded += async (_, __) =>
            {
                try
                {
                    await _opcServer.Start();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Error al arrancar OPC UA:\n{ex.Message}",
                        "OPC UA",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            };
            Loaded += (_, __) =>
{
    SliderB100.Value = _vm.B100Speed;
    SliderB101.Value = _vm.B101Speed;
    SliderB200.Value = _vm.B200Speed;
    SliderB300.Value = _vm.B300Speed;

    SliderTV400.Value = _vm.TV400Open;
    SliderLV200.Value = _vm.LV200Open;
    SliderLV201.Value = _vm.LV201Open;
    SliderFV300.Value = _vm.FV300Open;
};

            // ============================================================
            // TIMER SYNC VARS -> NODOS OPC UA
            // ============================================================
            _opcSyncTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(200)
            };

            _opcSyncTimer.Tick += (_, __) =>
            {
                _opcServer.SyncVariablesToOpcNodes();
                _alarmService.CheckAlarms(_vm.Vars);

                if (_vm.IsAuto) // 🔥 SOLO EN AUTO
                {
                    SyncUiFromVars();
                }
            };

            _opcSyncTimer.Start();

            // ============================================================
            // LANZAR UNITY
            // ============================================================
            LanzarSimulador();
        }

        // ============================================================
        // LANZAR SIMULADOR UNITY + CONTROL DE CIERRE
        // ============================================================
        private void SyncUiFromVars()
        {
            if (updating) return;
            updating = true;

            // BOMBAS
            SliderB100.Value = _vm.Vars.B100_Speed;
            SliderB101.Value = _vm.Vars.B101_Speed;
            SliderB200.Value = _vm.Vars.B200_Speed;
            SliderB300.Value = _vm.Vars.B300_Speed;

            // VÁLVULAS
            SliderTV400.Value = _vm.Vars.TV400_Open;
            SliderLV200.Value = _vm.Vars.LV200_Open;
            SliderLV201.Value = _vm.Vars.LV201_Open;
            SliderFV300.Value = _vm.Vars.FV300_Open;

            // TEXTBOX (MUY IMPORTANTE)
            TextTV400.Text = ((int)_vm.Vars.TV400_Open).ToString();
            TextLV200.Text = ((int)_vm.Vars.LV200_Open).ToString();
            TextLV201.Text = ((int)_vm.Vars.LV201_Open).ToString();
            TextFV300.Text = ((int)_vm.Vars.FV300_Open).ToString();

            updating = false;
        }
        private void LanzarSimulador()
        {
            if (!File.Exists(exeSimulador))
            {
                MessageBox.Show("No se encontró el ejecutable:\n" + exeSimulador);
                return;
            }

            procesoUnity = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = exeSimulador,
                    UseShellExecute = true
                },
                EnableRaisingEvents = true
            };

            // Si Unity se cierra -> cerrar WPF
            procesoUnity.Exited += (s, e) =>
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    Application.Current.Shutdown();
                });
            };

            procesoUnity.Start();

            Task.Run(() => ColocarVentanasInicial());
        }

        // ============================================================
        // CERRAR TODO
        // ============================================================
        protected override void OnClosed(EventArgs e)
        {
            _opcSyncTimer?.Stop();
            _opcServer?.Stop();

            try
            {
                if (procesoUnity != null && !procesoUnity.HasExited)
                    procesoUnity.Kill();
            }
            catch
            {
                // Ignorar errores al cerrar Unity
            }

            base.OnClosed(e);
        }

        // ============================================================
        // WIN32
        // ============================================================
        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        // ============================================================
        // COLOCAR WPF JUNTO A UNITY
        // ============================================================
        private void ColocarVentanasInicial()
        {
            Thread.Sleep(1500);

            if (procesoUnity == null)
                return;

            IntPtr handle = procesoUnity.MainWindowHandle;

            int retries = 10;
            while (handle == IntPtr.Zero && retries-- > 0)
            {
                Thread.Sleep(300);
                procesoUnity.Refresh();
                handle = procesoUnity.MainWindowHandle;
            }

            if (handle == IntPtr.Zero)
                return;

            if (GetWindowRect(handle, out RECT rect))
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    double unityLeft = rect.Left;
                    double unityTop = rect.Top;
                    double unityWidth = rect.Right - rect.Left;
                    double unityHeight = rect.Bottom - rect.Top;

                    this.Width = 400;
                    this.Height = unityHeight;

                    // Colocar WPF a la derecha de Unity
                    this.Left = unityLeft + unityWidth;
                    this.Top = unityTop;
                });
            }
        }

        // ============================================================
        // MODO AUTO / MANUAL
        // ============================================================
        private void ModeChanged(object sender, RoutedEventArgs e)
        {
            if (RbAuto == null || RbManual == null || PanelControlManual == null)
                return;

            bool isManual = RbManual.IsChecked == true;

            PanelControlManual.IsEnabled = isManual;
            _vm.IsAuto = !isManual;
        }

        // ============================================================
        // SYNC SLIDER -> TEXTBOX
        // ============================================================
        private void Sync(Slider slider, TextBox textBox)
        {
            if (updating) return;

            updating = true;
            textBox.Text = ((int)slider.Value).ToString();
            updating = false;
        }

        // ============================================================
        // SYNC TEXTBOX -> SLIDER
        // ============================================================
        private void SyncBack(TextBox textBox, Slider slider)
        {
            if (updating) return;

            updating = true;

            if (double.TryParse(textBox.Text, out double value))
            {
                value = Math.Clamp(value, 0, 100);
                slider.Value = value;
            }

            updating = false;
        }

        // ============================================================
        // EVENTOS SLIDERS
        // ============================================================
        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (sender == SliderB100)
            {
                Sync(SliderB100, TextB100);
                _vm.B100Speed = SliderB100.Value;
            }

            if (sender == SliderB101)
            {
                Sync(SliderB101, TextB101);
                _vm.B101Speed = SliderB101.Value;
            }

            if (sender == SliderB200)
            {
                Sync(SliderB200, TextB200);
                _vm.B200Speed = SliderB200.Value;
            }

            if (sender == SliderB300)
            {
                Sync(SliderB300, TextB300);
                _vm.B300Speed = SliderB300.Value;
            }

            if (sender == SliderTV400)
            {
                Sync(SliderTV400, TextTV400);
                _vm.TV400Open = SliderTV400.Value;
            }

            if (sender == SliderLV200)
            {
                Sync(SliderLV200, TextLV200);
                _vm.LV200Open = SliderLV200.Value;
            }

            if (sender == SliderLV201)
            {
                Sync(SliderLV201, TextLV201);
                _vm.LV201Open = SliderLV201.Value;
            }

            if (sender == SliderFV300)
            {
                Sync(SliderFV300, TextFV300);
                _vm.FV300Open = SliderFV300.Value;
            }
        }

        // ============================================================
        // EVENTOS TEXTBOX
        // ============================================================
        private void Text_ValueChanged(object sender, TextChangedEventArgs e)
        {
            if (sender == TextB100)
            {
                SyncBack(TextB100, SliderB100);
                _vm.B100Speed = SliderB100.Value;
            }

            if (sender == TextB101)
            {
                SyncBack(TextB101, SliderB101);
                _vm.B101Speed = SliderB101.Value;
            }

            if (sender == TextB200)
            {
                SyncBack(TextB200, SliderB200);
                _vm.B200Speed = SliderB200.Value;
            }

            if (sender == TextB300)
            {
                SyncBack(TextB300, SliderB300);
                _vm.B300Speed = SliderB300.Value;
            }

            if (sender == TextTV400)
            {
                SyncBack(TextTV400, SliderTV400);
                _vm.TV400Open = SliderTV400.Value;
            }

            if (sender == TextLV200)
            {
                SyncBack(TextLV200, SliderLV200);
                _vm.LV200Open = SliderLV200.Value;
            }

            if (sender == TextLV201)
            {
                SyncBack(TextLV201, SliderLV201);
                _vm.LV201Open = SliderLV201.Value;
            }

            if (sender == TextFV300)
            {
                SyncBack(TextFV300, SliderFV300);
                _vm.FV300Open = SliderFV300.Value;
            }
        }

        // ============================================================
        // EVENTOS CHECKBOX / TOGGLES / BOTONES DIGITALES
        // ============================================================
        private void B100_On_Checked(object sender, RoutedEventArgs e) => _vm.B100On = true;
        private void B100_On_Unchecked(object sender, RoutedEventArgs e) => _vm.B100On = false;

        private void B101_On_Checked(object sender, RoutedEventArgs e) => _vm.B101On = true;
        private void B101_On_Unchecked(object sender, RoutedEventArgs e) => _vm.B101On = false;

        private void B200_On_Checked(object sender, RoutedEventArgs e) => _vm.B200On = true;
        private void B200_On_Unchecked(object sender, RoutedEventArgs e) => _vm.B200On = false;

        private void B300_On_Checked(object sender, RoutedEventArgs e) => _vm.B300On = true;
        private void B300_On_Unchecked(object sender, RoutedEventArgs e) => _vm.B300On = false;

        private void XV105_Checked(object sender, RoutedEventArgs e) => _vm.XV105Open = true;
        private void XV105_Unchecked(object sender, RoutedEventArgs e) => _vm.XV105Open = false;

        private void XV203_Checked(object sender, RoutedEventArgs e) => _vm.XV203Open = true;
        private void XV203_Unchecked(object sender, RoutedEventArgs e) => _vm.XV203Open = false;

        private void XV202_Checked(object sender, RoutedEventArgs e) => _vm.XV202Open = true;
        private void XV202_Unchecked(object sender, RoutedEventArgs e) => _vm.XV202Open = false;

        private void XV302_Checked(object sender, RoutedEventArgs e) => _vm.XV302Open = true;
        private void XV302_Unchecked(object sender, RoutedEventArgs e) => _vm.XV302Open = false;

        private void XV304_Checked(object sender, RoutedEventArgs e) => _vm.XV304Open = true;
        private void XV304_Unchecked(object sender, RoutedEventArgs e) => _vm.XV304Open = false;

        private void MV_Checked(object sender, RoutedEventArgs e) => _vm.MVOpen = true;
        private void MV_Unchecked(object sender, RoutedEventArgs e) => _vm.MVOpen = false;

        private void Heater_Checked(object sender, RoutedEventArgs e) => _vm.HeaterOn = true;
        private void Heater_Unchecked(object sender, RoutedEventArgs e) => _vm.HeaterOn = false;

        // ============================================================
        // BOTÓN INICIALIZACIÓN
        // ============================================================
        private void ApplyInitValues_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(TbT1Level.Text, out double t1Level) &&
                double.TryParse(TbT1Temp.Text, out double t1Temp) &&
                double.TryParse(TbT2Level.Text, out double t2Level) &&
                double.TryParse(TbT3Level.Text, out double t3Level))
            {
                _vm.SetInitialValues(t1Level, t1Temp, t2Level, t3Level);
            }
        }

        // ============================================================
        // VALIDACIÓN NUMÉRICA
        // ============================================================
        private static readonly Regex _numericRegex = new Regex("^[0-9]*(\\.[0-9]*)?$");

        private void NumericOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (sender is not TextBox textBox)
                return;

            string newText = textBox.Text.Insert(textBox.SelectionStart, e.Text);
            e.Handled = !_numericRegex.IsMatch(newText);
        }

        private void NumericOnly_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is not TextBox textBox)
                return;

            if (!_numericRegex.IsMatch(textBox.Text))
            {
                textBox.Text = Regex.Replace(textBox.Text, "[^0-9.]", "");
                textBox.CaretIndex = textBox.Text.Length;
            }
        }
    }
}