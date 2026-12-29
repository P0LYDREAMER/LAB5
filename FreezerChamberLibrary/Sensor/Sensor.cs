using FreezerChamberLibrary.Common;
namespace FreezerChamberLibrary.Sensor

{
    public abstract class Sensor
    {
        public string Name { get; }
        public string Unit { get; }
        public double MinValue { get; }
        public double MaxValue { get; }
        public double Value { get; private set; }

        protected Sensor(string name, string unit, double min, double max)
        {
            Name = name;
            Unit = unit;
            MinValue = min;
            MaxValue = max;
            Value = min;
        }

        // Імітація сигналу від фізичного датчика (з обмеженням робочого діапазону)
        public void SetRawValue(double raw)
        {
            Value = MathUtil.Clamp(raw, MinValue, MaxValue);
        }

        public double Read()
        {
            return Value;
        }

        public override string ToString()
        {
            return string.Format("{0}: {1:F1} {2}", Name, Value, Unit);
        }
    }

    public class ThermistorSensor : Sensor
    {
        public ThermistorSensor() : base("Термістор", "°C", -50, 20) { }
    }

    public class HygrometerSensor : Sensor
    {
        public HygrometerSensor() : base("Гігрометр", "%", 0, 100) { }
    }
}