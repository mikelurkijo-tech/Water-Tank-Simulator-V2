using System;
using System.Collections.Generic;
using System.Windows;

namespace MiScadaWpf
{
    public class AlarmService
    {
        // Para no repetir alarmas continuamente
        private readonly HashSet<string> _activeAlarms = new();

        // =====================================================
        // ------------------ CHECK GENERAL ---------------------
        // =====================================================
        public void CheckAlarms(PlantVariables vars)
        {
            // 🔥 NIVELES
            CheckLevel("T1", vars.T1_LevelPercent);
            CheckLevel("T2", vars.T2_LevelPercent);
            CheckLevel("T3", vars.T3_LevelPercent);

            // 🔥 TEMPERATURA
            CheckTemperature(vars.T1_TempC);
        }

        // =====================================================
        // ------------------ NIVEL ALTO ------------------------
        // =====================================================
        private void CheckLevel(string tank, double level)
        {
            string id = $"{tank}_HIGH_LEVEL";

            if (level >= 99.0)
            {
                if (!_activeAlarms.Contains(id))
                {
                    _activeAlarms.Add(id);

                    ShowAlarm($"{tank} al 99%");
                }
            }
            else
            {
                _activeAlarms.Remove(id);
            }
        }

        // =====================================================
        // ------------------ TEMPERATURA -----------------------
        // =====================================================
        private void CheckTemperature(double temp)
        {
            string id = "T1_HIGH_TEMP";

            if (temp >= 99.0)
            {
                if (!_activeAlarms.Contains(id))
                {
                    _activeAlarms.Add(id);

                    ShowAlarm($"Temperatura T1 ≥ 99 ºC");
                }
            }
            else
            {
                _activeAlarms.Remove(id);
            }
        }

        // =====================================================
        // ------------------ POPUP -----------------------------
        // =====================================================
        private void ShowAlarm(string message)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(message,
                                "ALARMA",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
            });
        }
    }
}