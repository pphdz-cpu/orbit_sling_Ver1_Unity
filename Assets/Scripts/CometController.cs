using UnityEngine;

/// <summary>
/// Player comet controller. Drives continuous upward flight and will later
/// handle tether input, orbit joints, and slingshot release.
/// Attach to the player prefab with a Rigidbody2D.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class CometController : MonoBehaviour
{
    [Header("Flight")]
    [Tooltip("Constant upward speed applied every physics step.")]
    [SerializeField] private float upwardSpeed = 5f;

    private Rigidbody2D _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        // Keep the comet climbing while preserving horizontal momentum from physics.
        Vector2 velocity = _rigidbody.velocity;
        velocity.y = upwardSpeed;
        _rigidbody.velocity = velocity;
    }
}
