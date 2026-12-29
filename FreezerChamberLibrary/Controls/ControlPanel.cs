namespace FreezerChamberLibrary.Controls
{
    public class ControlPanel
    {
        public Button PowerButton { get; } = new Button("Активація");
        public Button DefrostButton { get; } = new Button("Розморозка");
        public Potentiometer TemperaturePotentiometer { get; } = new Potentiometer("Потрібна температура", -40, 0);
        public Potentiometer HumidityPotentiometer { get; } = new Potentiometer("Потрібна вологість", 70, 95);

        public bool IsPowerOn { get { return PowerButton.IsPressed; } }
        public bool DefrostRequested { get { return DefrostButton.IsPressed; } }
        public double TargetTemperature { get { return TemperaturePotentiometer.Value; } }
        public double TargetHumidity { get { return HumidityPotentiometer.Value; } }
    }
}