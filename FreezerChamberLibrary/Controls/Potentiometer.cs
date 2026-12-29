using FreezerChamberLibrary.Common;
namespace FreezerChamberLibrary.Controls

{
    public class Potentiometer
    {
        private double _position;

        public string Name { get; }
        public double MinValue { get; }
        public double MaxValue { get; }

        public Potentiometer(string name, double min, double max)
        {
            Name = name;
            MinValue = min;
            MaxValue = max;
        }

        // Положення рукоятки: від 0 до 1
        public double Position
        {
            get { return _position; }
            set { _position = MathUtil.Clamp(value, 0.0, 1.0); }
        }

        // Значення в одиницях вимірювання (°C або %)
        public double Value
        {
            get { return MinValue + _position * (MaxValue - MinValue); }
            set { Position = (value - MinValue) / (MaxValue - MinValue); }
        }
    }
}