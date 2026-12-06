using UnityEngine;

/// <summary>
/// Starter desktop locomotion controller for REBELS.
/// Uses Unity's legacy Input API. If the project uses the new Input System,
/// preserve this state logic and replace only the input-reading layer.
/// Animator parameters expected: Speed, Grounded, Crouched, Sprinting,
/// Sliding, Jump (trigger), Lean (float).
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class RebelsDesktopController : MonoBehaviour
{
    [Header("References")]
    public Transform cameraPivot;
    public Animator animator;

    [Header("Movement")]
    public float walkSpeed = 3.2f;
    public float runSpeed = 4.8f;
    public float sprintSpeed = 6.5f;
    public float crouchSpeed = 1.8f;
    public float rotationSpeed = 12f;
    public float gravity = -22f;
    public float jumpHeight = 1.15f;

    [Header("Crouch")]
    public float standingHeight = 1.8f;
    public float crouchHeight = 1.15f;
    public float crouchTransitionSpeed = 9f;

    [Header("Slide")]
    public float slideSpeed = 7.0f;
    public float slideDuration = 0.65f;
    public float slideRecovery = 0.45f;

    [Header("Camera")]
    public float mouseSensitivity = 2.0f;
    public float minPitch = -35f;
    public float maxPitch = 65f;
    public float leanAngle = 12f;
    public float leanOffset = 0.12f;

    CharacterController controller;
    Vector3 verticalVelocity;
    Vector3 slideDirection;
    float slideTimer;
    float recoveryTimer;
    float pitch;
    float currentHeight;
    bool crouched;
    bool sliding;
    float lean;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        currentHeight = controller.height;
        if (standingHeight <= 0f) standingHeight = controller.height;
        if (cameraPivot == null && Camera.main != null)
            cameraPivot = Camera.main.transform;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        ReadLook();
        ReadMovement();
        UpdateCrouchCapsule();
        UpdateAnimator();
    }

    void ReadLook()
    {
        if (cameraPivot == null) return;
        float mx = Input.GetAxis("Mouse X") * mouseSensitivity;
        float my = Input.GetAxis("Mouse Y") * mouseSensitivity;
        transform.Rotate(Vector3.up, mx, Space.World);
        pitch = Mathf.Clamp(pitch - my, minPitch, maxPitch);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        float targetLean = 0f;
        if (Input.GetKey(KeyCode.Q)) targetLean = -1f;
        if (Input.GetKey(KeyCode.E)) targetLean = 1f;
        lean = Mathf.MoveTowards(lean, targetLean, Time.deltaTime * 5f);
        // Camera lean is intentionally small. Do not move the movement capsule sideways.
        cameraPivot.localRotation *= Quaternion.Euler(0f, 0f, -lean * leanAngle);
    }

    void ReadMovement()
    {
        bool grounded = controller.isGrounded;
        if (grounded && verticalVelocity.y < 0f)
            verticalVelocity.y = -2f;

        if (recoveryTimer > 0f)
            recoveryTimer -= Time.deltaTime;

        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        input = Vector2.ClampMagnitude(input, 1f);
        Vector3 move = transform.right * input.x + transform.forward * input.y;

        bool wantsCrouch = Input.GetKey(KeyCode.LeftControl);
        bool wantsSprint = Input.GetKey(KeyCode.LeftShift) && input.y > 0.1f && !wantsCrouch;

        if (!sliding && Input.GetKeyDown(KeyCode.LeftControl) && grounded &&
            input.magnitude > 0.35f && wantsSprint && recoveryTimer <= 0f)
        {
            sliding = true;
            slideTimer = slideDuration;
            slideDirection = move.normalized;
        }

        if (sliding)
        {
            slideTimer -= Time.deltaTime;
            float t = Mathf.Clamp01(slideTimer / slideDuration);
            controller.Move(slideDirection * (slideSpeed * Mathf.Lerp(0.55f, 1f, t)) * Time.deltaTime);
            if (slideTimer <= 0f)
            {
                sliding = false;
                recoveryTimer = slideRecovery;
            }
            wantsCrouch = true;
        }
        else
        {
            crouched = wantsCrouch;
            float speed = crouched ? crouchSpeed : (wantsSprint ? sprintSpeed :
                (input.magnitude > 0.1f ? runSpeed : walkSpeed));
            controller.Move(move * speed * Time.deltaTime);
        }

        if (Input.GetKeyDown(KeyCode.Space) && grounded && !sliding)
        {
            verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            if (animator) animator.SetTrigger("Jump");
        }

        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move(verticalVelocity * Time.deltaTime);

        if (animator)
        {
            animator.SetBool("Grounded", grounded);
            animator.SetBool("Crouched", crouched || sliding);
            animator.SetBool("Sprinting", wantsSprint && !sliding);
            animator.SetBool("Sliding", sliding);
            animator.SetFloat("Speed", input.magnitude * (wantsSprint ? 1.5f : 1f));
            animator.SetFloat("Lean", lean);
        }
    }

    void UpdateCrouchCapsule()
    {
        float target = (crouched || sliding) ? crouchHeight : standingHeight;
        currentHeight = Mathf.MoveTowards(currentHeight, target,
            crouchTransitionSpeed * Time.deltaTime);

        // Keep capsule bottom at the same local Y. This prevents the capsule
        // from sinking as its height changes.
        float bottom = controller.center.y - controller.height * 0.5f;
        controller.height = currentHeight;
        Vector3 c = controller.center;
        c.y = bottom + currentHeight * 0.5f;
        controller.center = c;
    }

    void UpdateAnimator()
    {
        // Animator state parameters are updated in ReadMovement.
    }
}
