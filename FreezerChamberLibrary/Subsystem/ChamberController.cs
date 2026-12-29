using System;
using FreezerChamberLibrary.Subsystem;
using FreezerChamberLibrary.Controls;
using System.Collections.Generic;

namespace FreezerChamberLibrary.Subsystem
{
    public enum ChamberMode { Off, Cooling, Defrost }

    public class ChamberController
    {
        public const double TemperatureHysteresis = 1.0;
        public const double HumidityHysteresis = 2.0;
        public const double AlarmTemperatureDelta = 5.0;
        public const double AlarmHumidityDelta = 10.0;

        private readonly FreezerChamber _chamber;

        public ChamberMode Mode { get; private set; } = ChamberMode.Off;
        public bool AlarmActive { get; private set; }
        public string AlarmReason { get; private set; } = "";

        public ChamberController(FreezerChamber chamber)
        {
            _chamber = chamber;
        }

        // Один цикл роботи контролера
        public void Update()
        {
            ControlPanel panel = _chamber.Panel;

            if (!panel.IsPowerOn)
            {
                Mode = ChamberMode.Off;
                _chamber.Evaporator.Set(false);
                _chamber.Fogger.Set(false);
                SetAlarm("");
                return;
            }

            Mode = panel.DefrostRequested ? ChamberMode.Defrost : ChamberMode.Cooling;

            if (Mode == ChamberMode.Defrost)
            {
                _chamber.Evaporator.Set(false);
                _chamber.Fogger.Set(false);
            }
            else
            {
                ControlTemperature(panel.TargetTemperature);
                ControlHumidity(panel.TargetHumidity);
            }

            EvaluateAlarm(panel);
        }

        private void ControlTemperature(double target)
        {
            double t = _chamber.Thermistor.Read();
            if (t >= target + TemperatureHysteresis) _chamber.Evaporator.Set(true);
            else if (t <= target - TemperatureHysteresis) _chamber.Evaporator.Set(false);
        }

        private void ControlHumidity(double target)
        {
            double h = _chamber.Hygrometer.Read();
            if (h <= target - HumidityHysteresis) _chamber.Fogger.Set(true);
            else if (h >= target) _chamber.Fogger.Set(false);
        }

        private void EvaluateAlarm(ControlPanel panel)
        {
            List<string> reasons = new List<string>();

            if (!_chamber.DoorSensor.IsClosed)
                reasons.Add("двері відчинені");

            if (Mode == ChamberMode.Cooling)
            {
                if (Math.Abs(_chamber.Thermistor.Read() - panel.TargetTemperature) > AlarmTemperatureDelta)
                    reasons.Add("відхилення температури");
                if (Math.Abs(_chamber.Hygrometer.Read() - panel.TargetHumidity) > AlarmHumidityDelta)
                    reasons.Add("відхилення вологості");
            }

            SetAlarm(string.Join(", ", reasons));
        }

        private void SetAlarm(string reason)
        {
            AlarmReason = reason;
            AlarmActive = reason.Length > 0;
            _chamber.Buzzer.Set(AlarmActive);
            _chamber.AlarmLed.Set(AlarmActive);
        }
    }
}