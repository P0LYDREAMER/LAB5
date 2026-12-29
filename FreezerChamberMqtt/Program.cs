using FreezerChamberLibrary.Subsystem;
using FreezerChamberLibrary.Actuator;
using FreezerChamberLibrary.Controls;
using FreezerChamberLibrary.Sensor;
using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using MQTTnet;

namespace FreezerChamberAutomation
{
    public static class Program
    {
        // Зв'язок сенсора з MQTT-темою та одиницею вимірювання
        private record SensorConfiguration(string Topic, string Unit, Func<object> Read);

        private static string Flag(bool on)
        {
            return on ? "ON " : "OFF";
        }

        public static async Task Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            FreezerChamber chamber = new FreezerChamber(-15, 85);
            ChamberController controller = new ChamberController(chamber);

            chamber.Panel.PowerButton.Press();
            chamber.Panel.TemperaturePotentiometer.Value = -18;
            chamber.Panel.HumidityPotentiometer.Value = 85;

            SensorConfiguration[] sensors =
            {
                new("freezer/1/sensors/inside/temperature", "C",
                    () => Math.Round(chamber.Thermistor.Read(), 2)),
                new("freezer/1/sensors/inside/humidity", "%",
                    () => Math.Round(chamber.Hygrometer.Read(), 2)),
                new("freezer/1/sensors/door", "closed",
                    () => chamber.DoorSensor.IsClosed)
            };

            var factory = new MqttClientFactory();
            using var mqttClient = factory.CreateMqttClient();

            var options = new MqttClientOptionsBuilder()
                .WithTcpServer("127.0.0.1", 1883)
                .Build();

            await mqttClient.ConnectAsync(options);
            Console.WriteLine("Підключено до MQTT-брокера");

            for (int second = 0; second <= 600; second++)
            {
                // Симуляція: двері відчинені 120-150 с, розморожування 400-460 с
                chamber.DoorSensor.SetClosed(!(second >= 120 && second < 150));
                if (second == 400) chamber.Panel.DefrostButton.Press();
                if (second == 460) chamber.Panel.DefrostButton.Release();

                controller.Update();
                chamber.Simulate(1.0);

                if (second % 30 != 0) continue;

                string alarm = controller.AlarmActive ? controller.AlarmReason : "немає";
                Console.WriteLine(string.Format(
                    "{0,3} с | {1,6:F1} °C | {2,5:F1} % | {3,-8} | випар.: {4} | туман: {5} | тривога: {6}",
                    second,
                    chamber.Thermistor.Read(),
                    chamber.Hygrometer.Read(),
                    controller.Mode,
                    Flag(chamber.Evaporator.IsOn),
                    Flag(chamber.Fogger.IsOn),
                    alarm));

                foreach (var sensor in sensors)
                {
                    string payload = JsonSerializer.Serialize(new
                    {
                        value = sensor.Read(),
                        unit = sensor.Unit,
                        measuredAtUtc = DateTimeOffset.UtcNow
                    });

                    var message = new MqttApplicationMessageBuilder()
                        .WithTopic(sensor.Topic)
                        .WithPayload(payload)
                        .Build();

                    await mqttClient.PublishAsync(message);
                }

                await Task.Delay(TimeSpan.FromSeconds(2));
            }

            await mqttClient.DisconnectAsync();
            Console.WriteLine("Симуляцію завершено");
        }
    }
}