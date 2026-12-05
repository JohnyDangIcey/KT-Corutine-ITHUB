using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform _target;

    [Header("Offset & Smoothing")]
    [SerializeField] private Vector3 _offset = new Vector3(0f, 5f, -10f);
    [SerializeField] [Min(0f)] private float _smoothSpeed = 8f;
    [SerializeField] private bool _lookAtTarget = false;

    private void LateUpdate()
    {
        if (_target == null) return;

        Vector3 desiredPosition = _target.position + _offset;

        if (_smoothSpeed <= 0f)
        {
            transform.position = desiredPosition;
        }
        else
        {
            float t = 1f - Mathf.Exp(-_smoothSpeed * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desiredPosition, t);
        }

        if (_lookAtTarget)
        {
            transform.LookAt(_target.position);
        }
    }
}