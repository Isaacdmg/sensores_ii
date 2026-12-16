using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro; // Si usas UI Text legacy, usa UnityEngine.UI

public class SensorMonitor : MonoBehaviour
{
    public TextMeshProUGUI displayText;

    void OnEnable()
    {
        // Habilitar todos los sensores disponibles en el dispositivo
        foreach (var device in InputSystem.devices)
        {
            if (device is Sensor)
            {
                InputSystem.EnableDevice(device);
            }
        }
        
        // Habilitar brújula y GPS legacy
        Input.location.Start();
        Input.compass.enabled = true;
    }

    void OnDisable()
    {
        foreach (var device in InputSystem.devices)
        {
            if (device is Sensor && device.enabled)
            {
                InputSystem.DisableDevice(device);
            }
        }
    }

    void Update()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("=== SENSORES INPUT SYSTEM ===");

        if (Accelerometer.current != null && Accelerometer.current.enabled)
            sb.AppendLine($"Accelerometer: {Accelerometer.current.acceleration.ReadValue()}");

        if (Gyroscope.current != null && Gyroscope.current.enabled)
            sb.AppendLine($"Gyroscope: {Gyroscope.current.angularVelocity.ReadValue()}");

        if (GravitySensor.current != null && GravitySensor.current.enabled)
            sb.AppendLine($"Gravity: {GravitySensor.current.gravity.ReadValue()}");

        if (AttitudeSensor.current != null && AttitudeSensor.current.enabled)
            sb.AppendLine($"Attitude: {AttitudeSensor.current.attitude.ReadValue().eulerAngles}");

        if (LinearAccelerationSensor.current != null && LinearAccelerationSensor.current.enabled)
            sb.AppendLine($"LinearAccel: {LinearAccelerationSensor.current.acceleration.ReadValue()}");

        if (MagneticFieldSensor.current != null && MagneticFieldSensor.current.enabled)
            sb.AppendLine($"MagneticField (µT): {MagneticFieldSensor.current.magneticField.ReadValue()}");

        if (LightSensor.current != null && LightSensor.current.enabled)
            sb.AppendLine($"Light (lux): {LightSensor.current.lightLevel.ReadValue()}");

        if (PressureSensor.current != null && PressureSensor.current.enabled)
            sb.AppendLine($"Pressure (hPa): {PressureSensor.current.atmosphericPressure.ReadValue()}");

        if (ProximitySensor.current != null && ProximitySensor.current.enabled)
            sb.AppendLine($"Proximity (cm): {ProximitySensor.current.distance.ReadValue()}");

        if (HumiditySensor.current != null && HumiditySensor.current.enabled)
            sb.AppendLine($"Humidity (%): {HumiditySensor.current.relativeHumidity.ReadValue()}");

        if (AmbientTemperatureSensor.current != null && AmbientTemperatureSensor.current.enabled)
            sb.AppendLine($"Temperature (°C): {AmbientTemperatureSensor.current.ambientTemperature.ReadValue()}");

        if (StepCounter.current != null && StepCounter.current.enabled)
            sb.AppendLine($"Steps: {StepCounter.current.stepCounter.ReadValue()}");

        sb.AppendLine("\n=== BRÚJULA Y GPS ===");
        sb.AppendLine($"Compass TrueHeading: {Input.compass.trueHeading:F1}°");
        if (Input.location.status == LocationServiceStatus.Running)
        {
            var data = Input.location.lastData;
            sb.AppendLine($"GPS: Lat {data.latitude:F6}, Lon {data.longitude:F6}");
        }
        else
        {
            sb.AppendLine($"GPS Status: {Input.location.status}");
        }

        if (displayText != null)
            displayText.text = sb.ToString();
    }
}
