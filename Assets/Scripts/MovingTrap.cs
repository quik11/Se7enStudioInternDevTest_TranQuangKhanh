using UnityEngine;

/// <summary>
/// Smoothly moves a trap back and forth along a configurable world-space offset.
/// Uses a kinematic Rigidbody so triggers still fire reliably even when Char9 stands still.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(DeathZone))]
public class MovingTrap : MonoBehaviour
{
    [Header("Movement Path (World Space)")]
    [SerializeField] private Vector3 moveOffset = new Vector3(0f, 0f, 4f);
    [SerializeField] private bool oscillateAroundStart = true;

    [Header("Timing")]
    [SerializeField] private float speed = 2f;
    [SerializeField] private float phaseOffset = 0f;

    private Rigidbody _rb;
    private Vector3 _pointA;
    private Vector3 _pointB;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.isKinematic = true;
        _rb.useGravity = false;

        ComputeEndpoints(transform.position, out _pointA, out _pointB);
    }

    private void FixedUpdate()
    {
        // Smooth 0..1 sine wave so the trap eases smoothly at both ends
        float t = 0.5f * (1f + Mathf.Sin(Time.time * speed + phaseOffset));
        Vector3 targetPos = Vector3.Lerp(_pointA, _pointB, t);
        _rb.MovePosition(targetPos);
    }

    private void ComputeEndpoints(Vector3 origin, out Vector3 a, out Vector3 b)
    {
        if (oscillateAroundStart)
        {
            Vector3 half = moveOffset * 0.5f;
            a = origin - half;
            b = origin + half;
        }
        else
        {
            a = origin;
            b = origin + moveOffset;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origin = Application.isPlaying ? (_pointA + _pointB) * 0.5f : transform.position;
        if (Application.isPlaying && !oscillateAroundStart)
        {
            origin = _pointA;
        }

        ComputeEndpoints(origin, out Vector3 a, out Vector3 b);
        Gizmos.color = Color.red;
        Gizmos.DrawLine(a, b);
        Gizmos.DrawSphere(a, 0.12f);
        Gizmos.DrawSphere(b, 0.12f);
    }
}
