using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class AlarmLamp : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SecurityCamera securityCamera;
    [SerializeField] private Light lampLight;

    [Header("Alarm Settings")]
    [SerializeField] private float alarmDuration = 5f;
    [SerializeField] private float blinkSpeed = 4f;
    [SerializeField] private float maxLightIntensity = 6f;
    [SerializeField] private Color idleColor = new Color(0.25f, 0.05f, 0.05f);
    [SerializeField] private Color alarmColor = Color.red;

    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    private Material _material;
    private float _alarmTimer;

    private void Awake()
    {
        _material = GetComponent<Renderer>().material;
        _material.EnableKeyword("_EMISSION");
        SetLampState(0f);
    }

    private void OnEnable()
    {
        if (securityCamera != null)
            securityCamera.OnPlayerDetected += TriggerAlarm;
    }

    private void OnDisable()
    {
        if (securityCamera != null)
            securityCamera.OnPlayerDetected -= TriggerAlarm;
    }

    private void Update()
    {
        if (_alarmTimer <= 0f)
            return;

        _alarmTimer -= Time.deltaTime;

        if (_alarmTimer <= 0f)
        {
            _alarmTimer = 0f;
            SetLampState(0f);
            return;
        }

        float pulse = Mathf.PingPong(Time.time * blinkSpeed, 1f);
        SetLampState(pulse);
    }

    private void TriggerAlarm()
    {
        _alarmTimer = alarmDuration;
    }

    private void SetLampState(float intensityFactor)
    {
        if (_material != null)
        {
            _material.color = Color.Lerp(idleColor, alarmColor, intensityFactor);
            _material.SetColor(EmissionColorId, alarmColor * (intensityFactor * 2f));
        }

        if (lampLight != null)
        {
            lampLight.color = alarmColor;
            lampLight.intensity = maxLightIntensity * intensityFactor;
        }
    }
}