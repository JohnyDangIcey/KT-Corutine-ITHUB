using UnityEngine;

[RequireComponent(typeof(Collider))]
public class CameraButton : MonoBehaviour
{
    [SerializeField] private SecurityCamera securityCamera;
    [SerializeField] private KeyCode interactKey = KeyCode.F;

    private bool _playerInRange;

    private void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void Update()
    {
        if (_playerInRange && Input.GetKeyDown(interactKey) && securityCamera != null)
        {
            securityCamera.TogglePower();

            Light visionLight = securityCamera.GetComponentInChildren<Light>(true);
            if (visionLight != null)
                visionLight.enabled = securityCamera.IsWorking;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
            _playerInRange = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
            _playerInRange = false;
    }
}