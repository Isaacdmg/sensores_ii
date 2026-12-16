using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class SensorCharacter : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 4f;
    public float deadZone = 0.1f;
    public float tiltSensitivity = 2f;      // amplifica la inclinación
    public float rotationSpeed = 4f;
    public float headingOffset = 90f;       // ajuste por LandscapeLeft (prueba 90 / -90)

    [Header("Salto")]
    public float jumpThreshold = 1.5f;      // pico de aceleración vertical
    public float jumpCooldown = 0.6f;

    [Header("Rango GPS")]
    public double range = 0.0002;      // ±0,0002° (unos 20 m)
    double originLat, originLon;
    bool hasOrigin;
    public float secondsToDeath = 5f;

    Animator anim;
    Vector3 baseline;          // postura "neutra" calibrada
    bool hasBaseline;
    bool gpsReady;
    float outTimer, lastJump;
    bool dead;

    IEnumerator Start()
    {
        anim = GetComponent<Animator>();
        Screen.orientation = ScreenOrientation.LandscapeLeft;

        // Sensores del nuevo InputSystem (deshabilitados por defecto)
        if (Accelerometer.current != null) InputSystem.EnableDevice(Accelerometer.current);
        if (LinearAccelerationSensor.current != null)
            InputSystem.EnableDevice(LinearAccelerationSensor.current);

        // Permiso de ubicación en Android
#if UNITY_ANDROID
        if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(
                UnityEngine.Android.Permission.FineLocation))
        {
            UnityEngine.Android.Permission.RequestUserPermission(
                UnityEngine.Android.Permission.FineLocation);
            yield return new WaitForSeconds(1f);
        }
#endif
        // Brújula + GPS (trueHeading necesita la ubicación activa)
        Input.compass.enabled = true;
        Input.location.Start(1f, 1f);

        int wait = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && wait-- > 0)
            yield return new WaitForSeconds(1);
        gpsReady = Input.location.status == LocationServiceStatus.Running;
    }

    void Update()
    {
        if (anim == null) return;

        UpdateGpsState();
        if (dead) return;                       // fuera de rango: ignorar todo

        RotateToNorth();
        MoveWithAccelerometer();
        HandleAttackAndJump();
    }

    // a) Mirar siempre al norte
    void RotateToNorth()
    {
        float heading = Input.compass.trueHeading;
        // Si el usuario gira heading grados, el personaje gira -heading
        Quaternion target = Quaternion.Euler(0f, -heading + headingOffset, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, target,
                                              rotationSpeed * Time.deltaTime);
    }

    // b) Desplazamiento por inclinación
    void MoveWithAccelerometer()
    {
        if (Accelerometer.current == null || outTimer > 0f) { SetMove(0, 0); return; }

        Vector3 a = Accelerometer.current.acceleration.ReadValue();

        // Calibración: la primera lectura (o al tocar con dos dedos) fija la postura neutra
        if (!hasBaseline) { baseline = a; hasBaseline = true; }

        float x = (a.x - baseline.x) * tiltSensitivity;
        float z = -(a.z - baseline.z) * tiltSensitivity;   // z invertido

        if (Mathf.Abs(x) < deadZone) x = 0f;
        if (Mathf.Abs(z) < deadZone) z = 0f;
        x = Mathf.Clamp(x, -1f, 1f);
        z = Mathf.Clamp(z, -1f, 1f);

        transform.Translate(new Vector3(x, 0, z) * speed * Time.deltaTime, Space.Self);
        SetMove(x, z);
    }

    void SetMove(float x, float z)
    {
        anim.SetFloat("MoveX", x, 0.1f, Time.deltaTime);
        anim.SetFloat("MoveZ", z, 0.1f, Time.deltaTime);
    }

    // c) Rango de latitud/longitud
    void UpdateGpsState()
    {
        if (!gpsReady) return;
        var d = Input.location.lastData;

        // Esperar a tener una primera lectura válida y fijarla como centro del rango
        if (!hasOrigin)
        {
            if (d.latitude == 0 && d.longitude == 0) return;
            originLat = d.latitude;
            originLon = d.longitude;
            hasOrigin = true;
            Debug.Log($"Origen GPS: {originLat}, {originLon}");
            return;
        }

        bool inside = Mathf.Abs((float)(d.latitude - originLat)) <= range &&
                      Mathf.Abs((float)(d.longitude - originLon)) <= range;

        if (inside)
        {
            if (dead) { dead = false; anim.SetBool("IsDead", false); }   // reinicia en Idle
            outTimer = 0f;
            return;
        }

        // Fuera de rango
        outTimer += Time.deltaTime;
        SetMove(0, 0);                               // Idle
        if (!dead && outTimer > secondsToDeath)
        {
            dead = true;
            anim.SetBool("IsDead", true);            // Death
        }
    }

    // d) Attack (toque) y Jump (golpe vertical)
    void HandleAttackAndJump()
    {
        if (outTimer > 0f) return;

        var ts = Touchscreen.current;
        if (ts != null && ts.primaryTouch.press.wasPressedThisFrame)
            anim.SetTrigger("Attack");

        if (LinearAccelerationSensor.current != null && Time.time - lastJump > jumpCooldown)
        {
            float vertical = LinearAccelerationSensor.current.acceleration.ReadValue().y;
            if (vertical > jumpThreshold)            // golpe hacia arriba
            {
                anim.SetTrigger("Jump");
                lastJump = Time.time;
            }
        }
    }

    void OnDisable()
    {
        Input.location.Stop();
        Input.compass.enabled = false;
    }
}