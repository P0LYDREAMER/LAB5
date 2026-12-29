using FreezerChamberLibrary.Actuator;
using FreezerChamberLibrary.Controls;
using FreezerChamberLibrary.Sensor;
namespace FreezerChamberAutomation
{
    public abstract class Actuator
    {
        public string Name { get; }
        public bool IsOn { get; private set; }

        protected Actuator(string name)
        {
            Name = name;
        }

        public void Set(bool on)
        {
            IsOn = on;
        }
    }

    public class Evaporator : Actuator
    {
        public Evaporator() : base("Випаровувач") { }
    }

    public class Fogger : Actuator
    {
        public Fogger() : base("Туманогенератор") { }
    }

    public class Buzzer : Actuator
    {
        public Buzzer() : base("Базер") { }
    }

    public class StatusLed : Actuator
    {
        public StatusLed() : base("Світлодіод") { }
    }
}