using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using System.Windows.Threading;

namespace MiScadaWpf
{
    // ============================================================
    // ---------------------- MODO GENERAL -------------------------
    // ============================================================
    public enum GlobalMode
    {
        Manual = 0,
        Auto = 1
    }

    // ============================================================
    // ---------------------- VARIABLES BASE -----------------------
    // ============================================================

    public class PlantVariables
    {
        // ---------------- ACTUADORES ----------------
        public bool B100_On { get; set; }
        public double B100_Speed { get; set; }

        public bool B101_On { get; set; }
        public double B101_Speed { get; set; }

        public bool B200_On { get; set; }
        public double B200_Speed { get; set; }

        public bool B300_On { get; set; }
        public double B300_Speed { get; set; }

        public double TV400_Open { get; set; }
        public double LV200_Open { get; set; }
        public double LV201_Open { get; set; }
        public double FV300_Open { get; set; }

        public bool XV105_Open { get; set; }
        public bool XV203_Open { get; set; }
        public bool XV202_Open { get; set; }
        public bool XV302_Open { get; set; }
        public bool XV304_Open { get; set; }

        public bool Heater_On { get; set; }

        // MV NO se escribe desde OPC
        public bool MV_Open { get; set; }

        // ---------------- SENSORES ----------------
        public double T1_VolumeL { get; set; }
        public double T2_VolumeL { get; set; }
        public double T3_VolumeL { get; set; }

        public double T1_LevelPercent { get; set; }
        public double T2_LevelPercent { get; set; }
        public double T3_LevelPercent { get; set; }

        public double T1_TempC { get; set; }
        public double TT400_ReturnTempC { get; set; }

        // ---------------- MODO ----------------
        public bool AutoMode { get; set; }
    }

    // ============================================================
    // ---------------------- INPUTS MANUAL ------------------------
    // ============================================================
    public class ManualInputs
    {
        public bool B100_On { get; set; }
        public double B100_Speed { get; set; }

        public bool B101_On { get; set; }
        public double B101_Speed { get; set; }

        public bool B200_On { get; set; }
        public double B200_Speed { get; set; }

        public bool B300_On { get; set; }
        public double B300_Speed { get; set; }

        public double TV400_Open { get; set; }
        public double LV200_Open { get; set; }
        public double LV201_Open { get; set; }
        public double FV300_Open { get; set; }

        public bool XV105_Open { get; set; }
        public bool XV203_Open { get; set; }
        public bool XV202_Open { get; set; }
        public bool XV302_Open { get; set; }
        public bool XV304_Open { get; set; }

        public bool Heater_On { get; set; }

        // MV solo manual
        public bool MV_Open { get; set; }
    }

    // ============================================================
    // ----------------------- INPUTS OPC --------------------------
    // ============================================================
    public class OpcInputs
    {
        public bool B100_On { get; set; }
        public double B100_Speed { get; set; }

        public bool B101_On { get; set; }
        public double B101_Speed { get; set; }

        public bool B200_On { get; set; }
        public double B200_Speed { get; set; }

        public bool B300_On { get; set; }
        public double B300_Speed { get; set; }

        public double TV400_Open { get; set; }
        public double LV200_Open { get; set; }
        public double LV201_Open { get; set; }
        public double FV300_Open { get; set; }

        public bool XV105_Open { get; set; }
        public bool XV203_Open { get; set; }
        public bool XV202_Open { get; set; }
        public bool XV302_Open { get; set; }
        public bool XV304_Open { get; set; }

        public bool Heater_On { get; set; }
    }

    // ============================================================
    // ------------------------- CONTROLADOR -----------------------
    // ============================================================
    public class PlantController
    {
        private readonly PlantVariables _vars;
        private readonly ManualInputs _manual;
        private readonly OpcInputs _opc;

        public PlantController(PlantVariables vars, ManualInputs manual, OpcInputs opc)
        {
            _vars = vars;
            _manual = manual;
            _opc = opc;
        }

        public void UpdateActiveCommands()
        {
            if (!_vars.AutoMode)
            {
                _vars.B100_On = _manual.B100_On;
                _vars.B100_Speed = _manual.B100_Speed;

                _vars.B101_On = _manual.B101_On;
                _vars.B101_Speed = _manual.B101_Speed;

                _vars.B200_On = _manual.B200_On;
                _vars.B200_Speed = _manual.B200_Speed;

                _vars.B300_On = _manual.B300_On;
                _vars.B300_Speed = _manual.B300_Speed;

                _vars.TV400_Open = _manual.TV400_Open;
                _vars.LV200_Open = _manual.LV200_Open;
                _vars.LV201_Open = _manual.LV201_Open;
                _vars.FV300_Open = _manual.FV300_Open;

                _vars.XV105_Open = _manual.XV105_Open;
                _vars.XV203_Open = _manual.XV203_Open;
                _vars.XV202_Open = _manual.XV202_Open;
                _vars.XV302_Open = _manual.XV302_Open;
                _vars.XV304_Open = _manual.XV304_Open;

                _vars.Heater_On = _manual.Heater_On;

                // MV solo manual
                _vars.MV_Open = _manual.MV_Open;
            }
            else
            {
                _vars.B100_On = _opc.B100_On;
                _vars.B100_Speed = _opc.B100_Speed;

                _vars.B101_On = _opc.B101_On;
                _vars.B101_Speed = _opc.B101_Speed;

                _vars.B200_On = _opc.B200_On;
                _vars.B200_Speed = _opc.B200_Speed;

                _vars.B300_On = _opc.B300_On;
                _vars.B300_Speed = _opc.B300_Speed;

                _vars.TV400_Open = _opc.TV400_Open;
                _vars.LV200_Open = _opc.LV200_Open;
                _vars.LV201_Open = _opc.LV201_Open;
                _vars.FV300_Open = _opc.FV300_Open;

                _vars.XV105_Open = _opc.XV105_Open;
                _vars.XV203_Open = _opc.XV203_Open;
                _vars.XV202_Open = _opc.XV202_Open;
                _vars.XV302_Open = _opc.XV302_Open;
                _vars.XV304_Open = _opc.XV304_Open;

                _vars.Heater_On = _opc.Heater_On;
            }
        }
    }

    // ============================================================
    // --------------------------- PLANTA --------------------------
    // ============================================================
    public class Tank
    {
        public double CapacityL { get; }
        public double VolumeL { get; set; }
        public double TempC { get; set; }

        public Tank(double capacityL, double initialVolumeL, double initialTempC = 20.0)
        {
            CapacityL = capacityL;
            VolumeL = initialVolumeL;
            TempC = initialTempC;
        }

        public double LevelPercent => CapacityL <= 0 ? 0 : (VolumeL / CapacityL) * 100.0;

        public void Clamp()
        {
            VolumeL = Math.Clamp(VolumeL, 0.0, CapacityL);
        }
    }

    public class Pump
    {
        public bool On { get; set; }
        public double SpeedPercent { get; set; }
        public double K_Lps { get; }

        public Pump(double k_Lps) => K_Lps = k_Lps;

        public double FlowLps => (On ? 1.0 : 0.0) * (SpeedPercent / 100.0) * K_Lps;
    }

    public class AnalogValve
    {
        public double OpenPercent { get; set; }
        public double Factor => Math.Clamp(OpenPercent / 100.0, 0.0, 1.0);
    }

    public class DigitalValve
    {
        public bool Open { get; set; }
        public double Factor => Open ? 1.0 : 0.0;
    }

    public class Plant
    {
        public Tank T1 { get; } = new Tank(750, 500, 20);
        public Tank T2 { get; } = new Tank(300, 0, 20);
        public Tank T3 { get; } = new Tank(100, 0, 20);

        public Pump B100 { get; } = new Pump(5.0);
        public Pump B101 { get; } = new Pump(4.0);
        public Pump B200 { get; } = new Pump(2.0);
        public Pump B300 { get; } = new Pump(1.8);

        public AnalogValve TV400 { get; } = new AnalogValve();
        public AnalogValve LV200 { get; } = new AnalogValve();
        public AnalogValve LV201 { get; } = new AnalogValve();
        public AnalogValve FV300 { get; } = new AnalogValve();

        public DigitalValve XV105 { get; } = new DigitalValve();
        public DigitalValve XV203 { get; } = new DigitalValve();

        public DigitalValve XV202 { get; } = new DigitalValve();
        public DigitalValve XV302 { get; } = new DigitalValve();
        public DigitalValve XV304 { get; } = new DigitalValve();

        public DigitalValve MV { get; } = new DigitalValve();

        public bool HeaterOn { get; set; }

        public double TT400_ReturnTempC { get; set; } = 20.0;
    }

    // ============================================================
    // ------------------------ SIMULACIÓN -------------------------
    // ============================================================
    public class SimulationService
    {
        private readonly Plant _p;

        private const double Density_kg_per_L = 1.0;
        private const double Cp_kJ_per_kgC = 4.186;

        private const double AmbientC = 20.0;
        private const double HeatLossPerSecond = 0.010;

        private const double HeaterPower_kW = 30.0;

        public SimulationService(Plant plant) => _p = plant;

        public void Step(
            double dtSeconds,
            out double qRecirc_Lps,
            out double qJoinToB101_Lps,
            out double qT1ToT2_Lps,
            out double qT2ToT3_Lps,
            out double qT3ToT1_Lps)
        {
            double qB100 = _p.B100.FlowLps;
            bool mvOpen = _p.MV.Open;

            qRecirc_Lps = mvOpen ? (qB100 * _p.TV400.Factor) : 0.0;
            qJoinToB101_Lps = (!mvOpen) ? qB100 : 0.0;

            UpdateHeating(dtSeconds, qRecirc_Lps);

            double qB101 = _p.B101.FlowLps;
            double qLine = qB101 + qJoinToB101_Lps;

            qT1ToT2_Lps = qLine
                          * _p.XV105.Factor
                          * _p.XV203.Factor
                          * _p.LV200.Factor;

            Transfer(_p.T1, _p.T2, qT1ToT2_Lps, dtSeconds);

            qT2ToT3_Lps = _p.B200.FlowLps * _p.LV201.Factor;
            Transfer(_p.T2, _p.T3, qT2ToT3_Lps, dtSeconds);

            qT3ToT1_Lps =
                _p.XV202.Factor
                * _p.B300.FlowLps
                * _p.XV302.Factor
                * _p.FV300.Factor
                * _p.XV304.Factor;

            Transfer(_p.T3, _p.T1, qT3ToT1_Lps, dtSeconds);

            _p.T1.Clamp();
            _p.T2.Clamp();
            _p.T3.Clamp();
        }

        private void UpdateHeating(double dtSeconds, double qRecirc_Lps)
        {
            double dT_loss = -HeatLossPerSecond * (_p.T1.TempC - AmbientC) * dtSeconds;

            if (qRecirc_Lps <= 0.05)
            {
                _p.TT400_ReturnTempC = _p.T1.TempC - 0.5;
                _p.T1.TempC += dT_loss;
                return;
            }

            double power_kW = _p.HeaterOn ? HeaterPower_kW : 0.0;

            double mDot_kg_s = Math.Max(qRecirc_Lps * Density_kg_per_L, 0.001);
            double deltaT_flow_C = 0.0;

            if (power_kW > 0.0)
            {
                deltaT_flow_C = power_kW / (mDot_kg_s * Cp_kJ_per_kgC);
                deltaT_flow_C = Math.Clamp(deltaT_flow_C, 0.0, 25.0);
            }

            _p.TT400_ReturnTempC = _p.T1.TempC + deltaT_flow_C - 0.3;

            double v1_L = Math.Max(_p.T1.VolumeL, 1.0);
            double mixRate_per_s = qRecirc_Lps / v1_L;
            double dT_mix = (_p.TT400_ReturnTempC - _p.T1.TempC) * mixRate_per_s * dtSeconds;

            _p.T1.TempC += dT_mix + dT_loss;
        }

        private static void Transfer(Tank from, Tank to, double flowLps, double dtSeconds)
        {
            if (flowLps <= 0.0) return;

            double amount = flowLps * dtSeconds;

            amount = Math.Min(amount, from.VolumeL);
            amount = Math.Min(amount, to.CapacityL - to.VolumeL);

            from.VolumeL -= amount;
            to.VolumeL += amount;
        }
    }

    // ============================================================
    // --------------------------- VIEWMODEL -----------------------
    // ============================================================
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly Plant _p = new Plant();
        private readonly SimulationService _sim;
        private readonly DispatcherTimer _timer;

        private readonly PlantVariables _vars = new PlantVariables();
        private readonly ManualInputs _manualInputs = new ManualInputs();
        private readonly OpcInputs _opcInputs = new OpcInputs();
        private readonly PlantController _controller;

        private const double TankUiHeightPx = 160.0;

        private static readonly Brush BrushOff = Freeze(new SolidColorBrush(Color.FromRgb(30, 41, 59)));
        private static readonly Brush BrushOn = Freeze(new SolidColorBrush(Color.FromRgb(34, 197, 94)));
        private static readonly Brush BrushWarn = Freeze(new SolidColorBrush(Color.FromRgb(245, 158, 11)));
        private static readonly Brush BrushDigitalClosed = Freeze(new SolidColorBrush(Color.FromRgb(185, 28, 28)));
        private static readonly Brush BrushDigitalOpen = Freeze(new SolidColorBrush(Color.FromRgb(22, 163, 74)));

        public bool SimulationEnabled { get; set; } = true;
        public PlantVariables Vars => _vars;
        public ManualInputs Manual => _manualInputs;
        public OpcInputs Opc => _opcInputs;

        // -------------------- MODO --------------------
        private GlobalMode _mode = GlobalMode.Manual;

        public bool IsAuto
        {
            get => _mode == GlobalMode.Auto;
            set
            {
                var newMode = value ? GlobalMode.Auto : GlobalMode.Manual;
                if (newMode == _mode) return;

                _mode = newMode;
                _vars.AutoMode = (_mode == GlobalMode.Auto);

                OnPropertyChanged();
                OnPropertyChanged(nameof(IsManual));
                OnPropertyChanged(nameof(GlobalAuto));
                OnPropertyChanged(nameof(GlobalManual));
                OnPropertyChanged(nameof(IsGlobalManual));
                OnPropertyChanged(nameof(OpcUaStatusText));

                RaiseUiPermissions();
            }
        }

        public bool IsManual
        {
            get => _mode == GlobalMode.Manual;
            set => IsAuto = !value;
        }

        // Alias para tu XAML actual
        public bool GlobalAuto
        {
            get => IsAuto;
            set => IsAuto = value;
        }

        public bool GlobalManual
        {
            get => IsManual;
            set => IsManual = value;
        }

        public bool IsGlobalManual => IsManual;

        public string OpcUaStatusText => IsAuto
            ? "Modo actual: AUTO (control por OPC UA)"
            : "Modo actual: MANUAL (control por interfaz)";

        // -------------------- PERMISOS UI --------------------
        public bool UiCanEditAll => IsManual;
        public bool UiCanEditMV => true;

        public bool UiCanEditB100 => IsManual;
        public bool UiCanEditB101 => IsManual;
        public bool UiCanEditB200 => IsManual;
        public bool UiCanEditB300 => IsManual;

        public bool UiCanEditTV400 => IsManual;
        public bool UiCanEditLV200 => IsManual;
        public bool UiCanEditLV201 => IsManual;
        public bool UiCanEditFV300 => IsManual;

        public bool UiCanEditXV105 => IsManual;
        public bool UiCanEditXV203 => IsManual;
        public bool UiCanEditXV202 => IsManual;
        public bool UiCanEditXV302 => IsManual;
        public bool UiCanEditXV304 => IsManual;

        public bool UiCanEditHeater => IsManual;

        private void RaiseUiPermissions()
        {
            OnPropertyChanged(nameof(UiCanEditAll));
            OnPropertyChanged(nameof(UiCanEditMV));

            OnPropertyChanged(nameof(UiCanEditB100));
            OnPropertyChanged(nameof(UiCanEditB101));
            OnPropertyChanged(nameof(UiCanEditB200));
            OnPropertyChanged(nameof(UiCanEditB300));

            OnPropertyChanged(nameof(UiCanEditTV400));
            OnPropertyChanged(nameof(UiCanEditLV200));
            OnPropertyChanged(nameof(UiCanEditLV201));
            OnPropertyChanged(nameof(UiCanEditFV300));

            OnPropertyChanged(nameof(UiCanEditXV105));
            OnPropertyChanged(nameof(UiCanEditXV203));
            OnPropertyChanged(nameof(UiCanEditXV202));
            OnPropertyChanged(nameof(UiCanEditXV302));
            OnPropertyChanged(nameof(UiCanEditXV304));

            OnPropertyChanged(nameof(UiCanEditHeater));
        }

        // -------------------- SIM SPEED --------------------
        private double _simSpeed = 1.0;
        private string _simSpeedText = "1.0";
        private bool _simSpeedParseOk = true;

        public string SimSpeedText
        {
            get => _simSpeedText;
            set
            {
                _simSpeedText = value;
                OnPropertyChanged();

                var s = (value ?? "").Trim().Replace(',', '.');

                if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v))
                {
                    v = Math.Clamp(v, 0.05, 50.0);
                    _simSpeed = v;
                    _simSpeedParseOk = true;
                }
                else
                {
                    _simSpeedParseOk = false;
                }

                OnPropertyChanged(nameof(SimSpeedHint));
                OnPropertyChanged(nameof(SimSpeedAppliedText));
            }
        }
        

        public string SimSpeedHint => "Ej: 0.2 / 1 / 5 / 20";
        public string SimSpeedAppliedText => _simSpeedParseOk
            ? $"Aplicado: x{_simSpeed:0.##}"
            : $"Valor inválido. Aplicado: x{_simSpeed:0.##}";

        // -------------------- UI ACTUADORES --------------------
        private bool _b100On = false;
        public bool B100On
        {
            get => _b100On;
            set { _b100On = value; OnPropertyChanged(); }
        }

        private double _b100Speed = 55;
        public double B100Speed
        {
            get => _b100Speed;
            set
            {
                _b100Speed = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(B100SpeedText));
            }
        }
        public string B100SpeedText => $"Speed: {B100Speed:0}%";

        private bool _b101On = false;
        public bool B101On
        {
            get => _b101On;
            set { _b101On = value; OnPropertyChanged(); }
        }

        private double _b101Speed = 45;
        public double B101Speed
        {
            get => _b101Speed;
            set
            {
                _b101Speed = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(B101SpeedText));
            }
        }
        public string B101SpeedText => $"Speed: {B101Speed:0}%";

        private bool _b200On = false;
        public bool B200On
        {
            get => _b200On;
            set { _b200On = value; OnPropertyChanged(); }
        }

        private double _b200Speed = 50;
        public double B200Speed
        {
            get => _b200Speed;
            set
            {
                _b200Speed = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(B200SpeedText));
            }
        }
        public string B200SpeedText => $"Speed: {B200Speed:0}%";

        private bool _b300On = false;
        public bool B300On
        {
            get => _b300On;
            set { _b300On = value; OnPropertyChanged(); }
        }

        private double _b300Speed = 50;
        public double B300Speed
        {
            get => _b300Speed;
            set
            {
                _b300Speed = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(B300SpeedText));
            }
        }
        public string B300SpeedText => $"Speed: {B300Speed:0}%";

        private double _tv400Open = 45;
        public double TV400Open
        {
            get => _tv400Open;
            set { _tv400Open = value; OnPropertyChanged(); }
        }

        private double _lv200Open = 60;
        public double LV200Open
        {
            get => _lv200Open;
            set { _lv200Open = value; OnPropertyChanged(); }
        }

        private double _lv201Open = 70;
        public double LV201Open
        {
            get => _lv201Open;
            set { _lv201Open = value; OnPropertyChanged(); }
        }

        private double _fv300Open = 65;
        public double FV300Open
        {
            get => _fv300Open;
            set { _fv300Open = value; OnPropertyChanged(); }
        }

        private bool _xv105Open = true;
        public bool XV105Open
        {
            get => _xv105Open;
            set { _xv105Open = value; OnPropertyChanged(); }
        }

        private bool _xv203Open = true;
        public bool XV203Open
        {
            get => _xv203Open;
            set { _xv203Open = value; OnPropertyChanged(); }
        }

        private bool _xv202Open = true;
        public bool XV202Open
        {
            get => _xv202Open;
            set { _xv202Open = value; OnPropertyChanged(); }
        }

        private bool _xv302Open = true;
        public bool XV302Open
        {
            get => _xv302Open;
            set { _xv302Open = value; OnPropertyChanged(); }
        }

        private bool _xv304Open = true;
        public bool XV304Open
        {
            get => _xv304Open;
            set { _xv304Open = value; OnPropertyChanged(); }
        }

        private bool _mvOpen = true;
        public bool MVOpen
        {
            get => _mvOpen;
            set { _mvOpen = value; OnPropertyChanged(); }
        }

        private bool _heaterOn = false;
        public bool HeaterOn
        {
            get => _heaterOn;
            set
            {
                _heaterOn = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HeaterLongText));
                OnPropertyChanged(nameof(HeaterText));
            }
        }

        // -------------------- CONSTRUCTOR --------------------
        public void SetInitialValues(double t1Level, double t1Temp, double t2Level, double t3Level)
{
    // Convertir % → litros
    _p.T1.VolumeL = t1Level * 7.5;   // 750L
    _p.T2.VolumeL = t2Level * 3.0;   // 300L
    _p.T3.VolumeL = t3Level * 1.0;   // 100L

    // Temperatura
    _p.T1.TempC = t1Temp;

    // Sincronizar inmediatamente
    UpdateSensorsFromPlant();

    NotifyAll();
}
        public MainViewModel()
        {
            _sim = new SimulationService(_p);
            _controller = new PlantController(_vars, _manualInputs, _opcInputs);

            _vars.AutoMode = false;
            _vars.MV_Open = MVOpen;

            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
            _timer.Tick += (_, __) =>
            {
                if (!SimulationEnabled)
                    return;

                // =====================================================
                // 1) UI → manual (solo en manual)
                // =====================================================
                if (IsManual)
                {
                    UpdateManualInputsFromUi();
                }

                // =====================================================
                // 2) MV siempre manual
                // =====================================================
                _manualInputs.MV_Open = MVOpen;

                // =====================================================
                // 3) MODO
                // =====================================================
                _vars.AutoMode = IsAuto;

                // =====================================================
                // 4) OPC → OPC INPUTS (SOLO EN AUTO)
                // =====================================================
                if (IsAuto)
                {
                    CopyVarsToOpcInputs();
                }

                // =====================================================
                // 5) RESOLVER CONTROL
                // =====================================================
                _controller.UpdateActiveCommands();

                // =====================================================
                // 6) PROTEGER MV
                // =====================================================
                _vars.MV_Open = _manualInputs.MV_Open;

                // =====================================================
                // 7) APLICAR A PLANTA
                // =====================================================
                ApplyVarsToPlant();

                // =====================================================
                // 8) SIMULACIÓN
                // =====================================================
                double dt = 0.1 * _simSpeed;

                _sim.Step(dt,
                    out var qRecirc,
                    out var qJoin,
                    out var qT1T2,
                    out var qT2T3,
                    out var qT3T1);

                // =====================================================
                // 9) SENSORES → VARS
                // =====================================================
                UpdateSensorsFromPlant();

                // =====================================================
                // 10) VARS → UI (CLAVE)
                // =====================================================
                if (IsAuto)
                {
                    UpdateUiFromVars();
                }

                // =====================================================
                // 11) FLAGS + REFRESH
                // =====================================================
                UpdateFlowFlags(qRecirc, qJoin, qT1T2, qT2T3, qT3T1);
                RaiseAll();
            };

            _timer.Start();
        }
        private void CopyVarsToOpcInputs()
{
    _opcInputs.B100_On = _vars.B100_On;
    _opcInputs.B100_Speed = _vars.B100_Speed;

    _opcInputs.B101_On = _vars.B101_On;
    _opcInputs.B101_Speed = _vars.B101_Speed;

    _opcInputs.B200_On = _vars.B200_On;
    _opcInputs.B200_Speed = _vars.B200_Speed;

    _opcInputs.B300_On = _vars.B300_On;
    _opcInputs.B300_Speed = _vars.B300_Speed;

    _opcInputs.TV400_Open = _vars.TV400_Open;
    _opcInputs.LV200_Open = _vars.LV200_Open;
    _opcInputs.LV201_Open = _vars.LV201_Open;
    _opcInputs.FV300_Open = _vars.FV300_Open;

    _opcInputs.XV105_Open = _vars.XV105_Open;
    _opcInputs.XV203_Open = _vars.XV203_Open;
    _opcInputs.XV202_Open = _vars.XV202_Open;
    _opcInputs.XV302_Open = _vars.XV302_Open;
    _opcInputs.XV304_Open = _vars.XV304_Open;

    _opcInputs.Heater_On = _vars.Heater_On;
}

        // -------------------- SYNC UI -> MANUAL --------------------
        private void UpdateManualInputsFromUi()
        {
            _manualInputs.B100_On = B100On;
            _manualInputs.B100_Speed = Clamp01_100(B100Speed);

            _manualInputs.B101_On = B101On;
            _manualInputs.B101_Speed = Clamp01_100(B101Speed);

            _manualInputs.B200_On = B200On;
            _manualInputs.B200_Speed = Clamp01_100(B200Speed);

            _manualInputs.B300_On = B300On;
            _manualInputs.B300_Speed = Clamp01_100(B300Speed);

            _manualInputs.TV400_Open = Clamp01_100(TV400Open);
            _manualInputs.LV200_Open = Clamp01_100(LV200Open);
            _manualInputs.LV201_Open = Clamp01_100(LV201Open);
            _manualInputs.FV300_Open = Clamp01_100(FV300Open);

            _manualInputs.XV105_Open = XV105Open;
            _manualInputs.XV203_Open = XV203Open;
            _manualInputs.XV202_Open = XV202Open;
            _manualInputs.XV302_Open = XV302Open;
            _manualInputs.XV304_Open = XV304Open;

            _manualInputs.Heater_On = HeaterOn;
            _manualInputs.MV_Open = MVOpen;
        }

        // -------------------- SYNC VARS -> UI --------------------
        private void UpdateUiFromVars()
        {
            B100On = _vars.B100_On;
            B100Speed = _vars.B100_Speed;

            B101On = _vars.B101_On;
            B101Speed = _vars.B101_Speed;

            B200On = _vars.B200_On;
            B200Speed = _vars.B200_Speed;

            B300On = _vars.B300_On;
            B300Speed = _vars.B300_Speed;

            TV400Open = _vars.TV400_Open;
            LV200Open = _vars.LV200_Open;
            LV201Open = _vars.LV201_Open;
            FV300Open = _vars.FV300_Open;

            XV105Open = _vars.XV105_Open;
            XV203Open = _vars.XV203_Open;
            XV202Open = _vars.XV202_Open;
            XV302Open = _vars.XV302_Open;
            XV304Open = _vars.XV304_Open;

            HeaterOn = _vars.Heater_On;
        }

        // -------------------- SYNC VARS -> PLANTA --------------------
        private void ApplyVarsToPlant()
        {
            _p.B100.On = _vars.B100_On;
            _p.B100.SpeedPercent = Clamp01_100(_vars.B100_Speed);

            _p.B101.On = _vars.B101_On;
            _p.B101.SpeedPercent = Clamp01_100(_vars.B101_Speed);

            _p.B200.On = _vars.B200_On;
            _p.B200.SpeedPercent = Clamp01_100(_vars.B200_Speed);

            _p.B300.On = _vars.B300_On;
            _p.B300.SpeedPercent = Clamp01_100(_vars.B300_Speed);

            _p.TV400.OpenPercent = Clamp01_100(_vars.TV400_Open);
            _p.LV200.OpenPercent = Clamp01_100(_vars.LV200_Open);
            _p.LV201.OpenPercent = Clamp01_100(_vars.LV201_Open);
            _p.FV300.OpenPercent = Clamp01_100(_vars.FV300_Open);

            _p.XV105.Open = _vars.XV105_Open;
            _p.XV203.Open = _vars.XV203_Open;
            _p.XV202.Open = _vars.XV202_Open;
            _p.XV302.Open = _vars.XV302_Open;
            _p.XV304.Open = _vars.XV304_Open;

            _p.HeaterOn = _vars.Heater_On;
            _p.MV.Open = _vars.MV_Open;
        }
       
        // -------------------- SYNC PLANTA -> VARS --------------------
        private void UpdateSensorsFromPlant()
        {
            _vars.T1_VolumeL = _p.T1.VolumeL;
            _vars.T2_VolumeL = _p.T2.VolumeL;
            _vars.T3_VolumeL = _p.T3.VolumeL;

            _vars.T1_LevelPercent = _p.T1.LevelPercent;
            _vars.T2_LevelPercent = _p.T2.LevelPercent;
            _vars.T3_LevelPercent = _p.T3.LevelPercent;

            _vars.T1_TempC = _p.T1.TempC;
            _vars.TT400_ReturnTempC = _p.TT400_ReturnTempC;
        }

        private static double Clamp01_100(double v) => Math.Clamp(v, 0.0, 100.0);

        // -------------------- FLAGS DE FLUJO --------------------
        private bool _flowRecirc;
        public bool FlowRecirc
        {
            get => _flowRecirc;
            private set { _flowRecirc = value; OnPropertyChanged(); }
        }

        private bool _flowJoin;
        public bool FlowJoinToB101
        {
            get => _flowJoin;
            private set { _flowJoin = value; OnPropertyChanged(); }
        }

        // Alias para tu XAML
        public bool FlowJoin => FlowJoinToB101;

        private bool _flowT1T2;
        public bool FlowT1ToT2
        {
            get => _flowT1T2;
            private set { _flowT1T2 = value; OnPropertyChanged(); }
        }

        private bool _flowT2T3;
        public bool FlowT2ToT3
        {
            get => _flowT2T3;
            private set { _flowT2T3 = value; OnPropertyChanged(); }
        }

        private bool _flowT3T1;
        public bool FlowT3ToT1
        {
            get => _flowT3T1;
            private set { _flowT3T1 = value; OnPropertyChanged(); }
        }

        private bool _anyFlowFromT1;
        public bool AnyFlowFromT1
        {
            get => _anyFlowFromT1;
            private set { _anyFlowFromT1 = value; OnPropertyChanged(); }
        }

        // Alias para tu XAML
        public bool FlowB100In => AnyFlowFromT1;
        public bool FlowB100Out => FlowRecirc || FlowJoinToB101;
        public bool FlowB101In => AnyFlowFromT1;

        private void UpdateFlowFlags(double qRecirc, double qJoin, double qT1T2, double qT2T3, double qT3T1)
        {
            const double th = 0.12;

            FlowRecirc = qRecirc > th;
            FlowJoinToB101 = qJoin > th;
            FlowT1ToT2 = qT1T2 > th;
            FlowT2ToT3 = qT2T3 > th;
            FlowT3ToT1 = qT3T1 > th;

            AnyFlowFromT1 = FlowRecirc || FlowJoinToB101 || FlowT1ToT2;

            OnPropertyChanged(nameof(FlowJoin));
            OnPropertyChanged(nameof(FlowB100In));
            OnPropertyChanged(nameof(FlowB100Out));
            OnPropertyChanged(nameof(FlowB101In));
        }

        // -------------------- TEXTOS / UI --------------------
        public double T1LevelPx => (_vars.T1_LevelPercent / 100.0) * TankUiHeightPx;
        public double T2LevelPx => (_vars.T2_LevelPercent / 100.0) * TankUiHeightPx;
        public double T3LevelPx => (_vars.T3_LevelPercent / 100.0) * TankUiHeightPx;

        public string T1LevelText => $"LT1: {_vars.T1_VolumeL:0} L ({_vars.T1_LevelPercent:0}%)";
        public string T2LevelText => $"LT200: {_vars.T2_VolumeL:0} L ({_vars.T2_LevelPercent:0}%)";
        public string T3LevelText => $"LT202-A: {_vars.T3_VolumeL:0} L ({_vars.T3_LevelPercent:0}%)";

        public string T1TempText => $"TT1: {_vars.T1_TempC:0.0} °C";
        public string TT400Text => $"{_vars.TT400_ReturnTempC:0.0} °C";

        public string TV400Text => $"Open: {_p.TV400.OpenPercent:0}%";
        public string LV200Text => $"Open: {_p.LV200.OpenPercent:0}%";
        public string LV201Text => $"Open: {_p.LV201.OpenPercent:0}%";
        public string FV300Text => $"Open: {_p.FV300.OpenPercent:0}%";

        // Alias para tu XAML
        public string HeaterText => HeaterOn ? "ON" : "OFF";
        public string HeaterLongText => $"R400: {(_p.HeaterOn ? "ON" : "OFF")} | TT400: {_vars.TT400_ReturnTempC:0.0} °C";

        public Brush B100Brush => _p.B100.On ? BrushOn : BrushOff;
        public Brush B101Brush => _p.B101.On ? BrushOn : BrushOff;
        public Brush B200Brush => _p.B200.On ? BrushOn : BrushOff;
        public Brush B300Brush => _p.B300.On ? BrushOn : BrushOff;

        public Brush XV105Brush => _p.XV105.Open ? BrushDigitalOpen : BrushDigitalClosed;
        public Brush XV203Brush => _p.XV203.Open ? BrushDigitalOpen : BrushDigitalClosed;
        public Brush XV202Brush => _p.XV202.Open ? BrushDigitalOpen : BrushDigitalClosed;
        public Brush XV302Brush => _p.XV302.Open ? BrushDigitalOpen : BrushDigitalClosed;
        public Brush XV304Brush => _p.XV304.Open ? BrushDigitalOpen : BrushDigitalClosed;

        public Brush MVBrush => _p.MV.Open ? BrushDigitalOpen : BrushDigitalClosed;
        public Brush R400Brush => _p.HeaterOn ? BrushWarn : BrushOff;

        // -------------------- REFRESH --------------------
        private void RaiseAll()
        {
            OnPropertyChanged(nameof(T1LevelPx));
            OnPropertyChanged(nameof(T2LevelPx));
            OnPropertyChanged(nameof(T3LevelPx));

            OnPropertyChanged(nameof(T1LevelText));
            OnPropertyChanged(nameof(T2LevelText));
            OnPropertyChanged(nameof(T3LevelText));

            OnPropertyChanged(nameof(T1TempText));
            OnPropertyChanged(nameof(TT400Text));

            OnPropertyChanged(nameof(TV400Text));
            OnPropertyChanged(nameof(LV200Text));
            OnPropertyChanged(nameof(LV201Text));
            OnPropertyChanged(nameof(FV300Text));

            OnPropertyChanged(nameof(HeaterText));
            OnPropertyChanged(nameof(HeaterLongText));

            OnPropertyChanged(nameof(B100Brush));
            OnPropertyChanged(nameof(B101Brush));
            OnPropertyChanged(nameof(B200Brush));
            OnPropertyChanged(nameof(B300Brush));

            OnPropertyChanged(nameof(XV105Brush));
            OnPropertyChanged(nameof(XV203Brush));
            OnPropertyChanged(nameof(XV202Brush));
            OnPropertyChanged(nameof(XV302Brush));
            OnPropertyChanged(nameof(XV304Brush));

            OnPropertyChanged(nameof(MVBrush));
            OnPropertyChanged(nameof(R400Brush));

            OnPropertyChanged(nameof(B100SpeedText));
            OnPropertyChanged(nameof(B101SpeedText));
            OnPropertyChanged(nameof(B200SpeedText));
            OnPropertyChanged(nameof(B300SpeedText));
        }
        public void NotifyAll()
        {


            OnPropertyChanged(nameof(T1LevelPx));
            OnPropertyChanged(nameof(T2LevelPx));
            OnPropertyChanged(nameof(T3LevelPx));

            OnPropertyChanged(nameof(T1LevelText));
            OnPropertyChanged(nameof(T2LevelText));
            OnPropertyChanged(nameof(T3LevelText));
            OnPropertyChanged(nameof(T1TempText));
        }

        private static Brush Freeze(SolidColorBrush b)
        {
            b.Freeze();
            return b;
        }

        // -------------------- INotifyPropertyChanged --------------------
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}