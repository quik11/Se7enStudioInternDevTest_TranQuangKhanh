using UnityEngine;

/// <summary>
/// Controls third-person character movement (WASD), jumping (Space), Animator states,
/// Win freeze/pose, and Checkpoint respawning.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4.5f;
    [SerializeField] private float groundAcceleration = 22f;
    [SerializeField] private float groundDeceleration = 35f;
    [SerializeField] private float airAcceleration = 8f;
    [SerializeField] private float rotationSpeed = 14f;

    [Header("Jump & Gravity")]
    [SerializeField] private float jumpHeight = 1.6f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float fallGravityMultiplier = 1.6f;
    [SerializeField] private float coyoteTime = 0.12f;
    [SerializeField] private float jumpBufferTime = 0.12f;

    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private Transform cameraTransform;

    private CharacterController _controller;
    private Vector3 _horizontalVelocity;
    private float _verticalVelocity;
    private float _coyoteTimer;
    private float _jumpBufferTimer;
    private bool _isDead;
    private bool _hasWon;
    private float _interactLockTimer;

    private Vector3 _checkpointPosition;
    private Quaternion _checkpointRotation;
    private bool _hasCheckpoint;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int InteractHash = Animator.StringToHash("Interact");
    private static readonly int DeathHash = Animator.StringToHash("Death");
    private static readonly int WinHash = Animator.StringToHash("Win");

    public bool IsDead => _isDead;
    public bool HasWon => _hasWon;
    public bool HasCheckpoint => _hasCheckpoint;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    private void Start()
    {
        _checkpointPosition = transform.position;
        _checkpointRotation = transform.rotation;
    }

    private void Update()
    {
        if (_hasWon)
        {
            // Freeze position & zero gravity so Char9 hovers cleanly in the winning pose
            return;
        }

        if (_isDead)
        {
            ApplyGravityOnly();
            return;
        }

        if (_interactLockTimer > 0f)
        {
            _interactLockTimer -= Time.deltaTime;
            _horizontalVelocity = Vector3.MoveTowards(_horizontalVelocity, Vector3.zero, groundDeceleration * Time.deltaTime);
            SetAnimatorMove(0f, _controller.isGrounded);
            ApplyGravityOnly();
            return;
        }

        bool isGrounded = _controller.isGrounded;

        if (isGrounded)
        {
            _coyoteTimer = coyoteTime;
            if (_verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }
        }
        else
        {
            _coyoteTimer -= Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            _jumpBufferTimer = jumpBufferTime;
        }
        else
        {
            _jumpBufferTimer -= Time.deltaTime;
        }

        // Horizontal movement relative to camera
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 inputDir = new Vector3(horizontal, 0f, vertical).normalized;
        bool hasInput = inputDir.sqrMagnitude >= 0.01f;

        Vector3 targetHorizontalVel = Vector3.zero;
        if (hasInput)
        {
            Vector3 moveDir = GetCameraRelativeDirection(inputDir);
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
            targetHorizontalVel = moveDir * moveSpeed;
        }

        float rate = isGrounded ? (hasInput ? groundAcceleration : groundDeceleration) : airAcceleration;
        _horizontalVelocity = Vector3.MoveTowards(_horizontalVelocity, targetHorizontalVel, rate * Time.deltaTime);

        // Execute jump using coyote time + jump buffer
        if (_jumpBufferTimer > 0f && _coyoteTimer > 0f)
        {
            _verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            _coyoteTimer = 0f;
            _jumpBufferTimer = 0f;
            if (animator != null)
            {
                animator.ResetTrigger(JumpHash);
                animator.SetTrigger(JumpHash);
            }
        }

        // Snappier fall gravity
        float currentGravity = _verticalVelocity < 0f ? gravity * fallGravityMultiplier : gravity;
        _verticalVelocity += currentGravity * Time.deltaTime;

        Vector3 finalMove = (_horizontalVelocity + Vector3.up * _verticalVelocity) * Time.deltaTime;
        CollisionFlags flags = _controller.Move(finalMove);

        // Prevent sticking to ceilings (e.g. inside vent tunnels)
        if ((flags & CollisionFlags.Above) != 0 && _verticalVelocity > 0f)
        {
            _verticalVelocity = 0f;
        }

        float animSpeed = hasInput ? (_horizontalVelocity.magnitude / Mathf.Max(0.01f, moveSpeed)) : 0f;
        SetAnimatorMove(animSpeed, _controller.isGrounded);
    }

    /// <summary>
    /// Plays the Interact animation and briefly pauses movement.
    /// </summary>
    public void TriggerInteract(float lockDuration = 0.5f)
    {
        if (_isDead || _hasWon) return;
        _interactLockTimer = lockDuration;
        if (animator != null)
        {
            animator.SetTrigger(InteractHash);
        }
    }

    /// <summary>
    /// Plays the Death animation and locks player input.
    /// </summary>
    public void Die()
    {
        if (_isDead || _hasWon) return;
        _isDead = true;
        _horizontalVelocity = Vector3.zero;
        if (animator != null)
        {
            animator.SetFloat(SpeedHash, 0f);
            animator.SetTrigger(DeathHash);
        }
    }

    /// <summary>
    /// Freezes Char9 in place (gravity = 0) and triggers optional looping Win pose.
    /// </summary>
    public void Win()
    {
        if (_hasWon || _isDead) return;
        _hasWon = true;
        _horizontalVelocity = Vector3.zero;
        _verticalVelocity = 0f;

        if (animator != null)
        {
            animator.SetFloat(SpeedHash, 0f);
            animator.SetBool(IsGroundedHash, true);
            if (HasAnimatorParameter(WinHash))
            {
                animator.SetTrigger(WinHash);
            }
        }
    }

    /// <summary>
    /// Saves the latest checkpoint transform (e.g. entrance of Room 2).
    /// </summary>
    public void SetCheckpoint(Vector3 position, Quaternion rotation)
    {
        _checkpointPosition = position;
        _checkpointRotation = rotation;
        _hasCheckpoint = true;
    }

    /// <summary>
    /// Revives Char9 and teleports back to the saved checkpoint.
    /// </summary>
    public void RespawnAtCheckpoint()
    {
        _isDead = false;
        _hasWon = false;
        _horizontalVelocity = Vector3.zero;
        _verticalVelocity = 0f;
        _coyoteTimer = 0f;
        _jumpBufferTimer = 0f;
        _interactLockTimer = 0f;

        _controller.enabled = false;
        transform.SetPositionAndRotation(_checkpointPosition, _checkpointRotation);
        _controller.enabled = true;

        if (animator != null)
        {
            animator.ResetTrigger(DeathHash);
            animator.ResetTrigger(JumpHash);
            animator.ResetTrigger(InteractHash);
            if (HasAnimatorParameter(WinHash))
            {
                animator.ResetTrigger(WinHash);
            }
            animator.SetFloat(SpeedHash, 0f);
            animator.SetBool(IsGroundedHash, true);
            animator.Play("Idle", 0, 0f);
        }
    }

    private bool HasAnimatorParameter(int paramHash)
    {
        if (animator == null) return false;
        AnimatorControllerParameter[] parameters = animator.parameters;
        for (int i = 0; i < parameters.Length; i++)
        {
            if (parameters[i].nameHash == paramHash)
            {
                return true;
            }
        }
        return false;
    }

    private Vector3 GetCameraRelativeDirection(Vector3 inputDir)
    {
        if (cameraTransform == null)
        {
            return inputDir;
        }

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        return (camForward * inputDir.z + camRight * inputDir.x).normalized;
    }

    private void ApplyGravityOnly()
    {
        if (_controller.isGrounded && _verticalVelocity < 0f)
        {
            _verticalVelocity = -2f;
        }
        _verticalVelocity += gravity * fallGravityMultiplier * Time.deltaTime;
        _controller.Move((_horizontalVelocity + Vector3.up * _verticalVelocity) * Time.deltaTime);
    }

    private void SetAnimatorMove(float normalizedSpeed, bool isGrounded)
    {
        if (animator == null) return;
        animator.SetFloat(SpeedHash, normalizedSpeed);
        animator.SetBool(IsGroundedHash, isGrounded);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (_isDead || _hasWon) return;

        DeathZone deathZone = hit.collider.GetComponentInParent<DeathZone>();
        if (deathZone != null)
        {
            deathZone.TriggerDeath(this);
        }
    }
}
