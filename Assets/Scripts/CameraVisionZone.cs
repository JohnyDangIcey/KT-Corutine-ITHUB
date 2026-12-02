using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class CameraVisionZone : MonoBehaviour
{
    [SerializeField] private SecurityCamera securityCamera;

    private bool _playerInside;

    private void Awake()
    {
        if (securityCamera == null)
            securityCamera = GetComponentInParent<SecurityCamera>();

        Collider col = GetComponent<Collider>();
        if (col is MeshCollider meshCollider)
            meshCollider.convex = true;

        col.isTrigger = true;

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    private void Update()
    {
        if (_playerInside && securityCamera != null && securityCamera.IsWorking)
        {
            securityCamera.NotifyPlayerDetected();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
        {
            _playerInside = true;

            if (securityCamera != null && securityCamera.IsWorking)
                securityCamera.NotifyPlayerDetected();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
        {
            _playerInside = false;
        }
    }
}