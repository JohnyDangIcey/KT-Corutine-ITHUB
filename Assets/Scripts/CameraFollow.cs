using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeed = 8f;

    private Vector3 _initialCameraPos;
    private Vector3 _initialTargetPos;
    private Vector3 _moveAxis;

    private void Start()
    {
        if (target == null)
            return;

        _initialCameraPos = transform.position;
        _initialTargetPos = target.position;
        _moveAxis = Vector3.ProjectOnPlane(transform.right, Vector3.up).normalized;
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 targetDelta = target.position - _initialTargetPos;
        float shift = Vector3.Dot(targetDelta, _moveAxis);
        Vector3 desiredPosition = _initialCameraPos + _moveAxis * shift;

        transform.position = smoothSpeed > 0f
            ? Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime)
            : desiredPosition;
    }
}