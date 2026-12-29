using System;
using FreezerChamberLibrary.Actuator;
using FreezerChamberLibrary.Controls;
using FreezerChamberLibrary.Sensor;
namespace FreezerChamberLibrary.Subsystem
{
    // Об'єкт керування: датчики, виконавчі пристрої, панель і проста фізична модель
    public class FreezerChamber
    {
        private const double CoolingRate = 0.05;   // °C/с при увімкненому випаровувачі
        private const double FoggingRate = 0.3;    // %/с при увімкненому туманогенераторі

        public ThermistorSensor Thermistor { get; } = new ThermistorSensor();
        public HygrometerSensor Hygrometer { get; } = new HygrometerSensor();
        public DoorContactSensor DoorSensor { get; } = new DoorContactSensor();

        public Evaporator Evaporator { get; } = new Evaporator();
        public Fogger Fogger { get; } = new Fogger();
        public Buzzer Buzzer { get; } = new Buzzer();
        public StatusLed AlarmLed { get; } = new StatusLed();

        public ControlPanel Panel { get; } = new ControlPanel();

        public double AmbientTemperature { get; set; } = 20.0;
        public double AmbientHumidity { get; set; } = 60.0;

        public FreezerChamber(double initialTemperature, double initialHumidity)
        {
            Thermistor.SetRawValue(initialTemperature);
            Hygrometer.SetRawValue(initialHumidity);
        }

        // Спрощена фізична модель на інтервалі seconds
        public void Simulate(double seconds)
        {
            double leak = DoorSensor.IsClosed ? 0.0005 : 0.006;
            double t = Thermistor.Read();
            t += (AmbientTemperature - t) * leak * seconds;
            if (Evaporator.IsOn) t -= CoolingRate * seconds;
            Thermistor.SetRawValue(t);

            double humidityLeak = DoorSensor.IsClosed ? 0.001 : 0.02;
            double h = Hygrometer.Read();
            h += (AmbientHumidity - h) * humidityLeak * seconds;
            if (Fogger.IsOn) h += FoggingRate * seconds;
            Hygrometer.SetRawValue(h);
        }
    }
}
