using System.Collections;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody))]
public class PlayerCombatMovement : MonoBehaviour
{
    [Header("Movimentação & Pulo")]
    public float moveSpeed = 6f;
    public float jumpForce = 9f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Combate")]
    public GameObject attackHitbox;
    public float attackDuration = 0.22f;
    public float attackForwardDistance = 1.5f;
    public float attackCooldown = 0.35f;

    [Header("Referências")]
    public Animator animator;

    private Rigidbody rb;
    private SpriteRenderer slashSprite;
    private float moveInput;
    private bool isGrounded;
    private bool canAttack = true;
    private float lockedZ;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        lockedZ = transform.position.z;

        if (attackHitbox != null)
        {
            slashSprite = attackHitbox.GetComponentInChildren<SpriteRenderer>(true);
            attackHitbox.SetActive(false);
        }
    }

    void Update()
    {
        ReadInputs(out moveInput, out bool jumpPressed, out bool attackPressed);

        if (moveInput > 0.05f)
            transform.localScale = new Vector3(1f, 1f, 1f);
        else if (moveInput < -0.05f)
            transform.localScale = new Vector3(-1f, 1f, 1f);

        if (groundCheck != null)
            isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);

        if (jumpPressed && isGrounded)
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, 0f);

        if (attackPressed && canAttack)
            StartCoroutine(AttackRoutine());

        UpdateAnimator();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(moveInput * moveSpeed, rb.linearVelocity.y, 0f);

        Vector3 pos = transform.position;
        pos.z = lockedZ;
        transform.position = pos;
    }

    private void ReadInputs(out float horizontal, out bool jump, out bool attack)
    {
        horizontal = 0f;
        jump = false;
        attack = false;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontal -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontal += 1f;

            if (Keyboard.current.spaceKey.wasPressedThisFrame ||
                Keyboard.current.wKey.wasPressedThisFrame ||
                Keyboard.current.upArrowKey.wasPressedThisFrame)
                jump = true;

            if (Keyboard.current.jKey.wasPressedThisFrame || Keyboard.current.zKey.wasPressedThisFrame)
                attack = true;
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            attack = true;

        if (Gamepad.current != null)
        {
            float stickX = Gamepad.current.leftStick.x.ReadValue();
            if (Mathf.Abs(stickX) > 0.2f)
                horizontal = stickX;
            else if (Gamepad.current.dpad.left.isPressed)
                horizontal = -1f;
            else if (Gamepad.current.dpad.right.isPressed)
                horizontal = 1f;

            if (Gamepad.current.buttonSouth.wasPressedThisFrame)
                jump = true;

            if (Gamepad.current.buttonWest.wasPressedThisFrame || Gamepad.current.rightTrigger.wasPressedThisFrame)
                attack = true;
        }

        horizontal = Mathf.Clamp(horizontal, -1f, 1f);
#else
        horizontal = Input.GetAxisRaw("Horizontal");
        jump = Input.GetButtonDown("Jump");
        attack = Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.J) || Input.GetButtonDown("Fire1");
#endif
    }

    private void UpdateAnimator()
    {
        if (animator == null || animator.runtimeAnimatorController == null) return;

        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.name == "Speed") animator.SetFloat("Speed", Mathf.Abs(moveInput));
            else if (param.name == "IsGrounded") animator.SetBool("IsGrounded", isGrounded);
        }
    }

    private IEnumerator AttackRoutine()
    {
        canAttack = false;

        if (animator != null && animator.runtimeAnimatorController != null)
        {
            foreach (AnimatorControllerParameter param in animator.parameters)
            {
                if (param.name == "Attack") animator.SetTrigger("Attack");
            }
        }

        if (attackHitbox != null)
        {
            Vector3 startLocalPos = attackHitbox.transform.localPosition;
            Vector3 endLocalPos = startLocalPos + new Vector3(attackForwardDistance, 0f, 0f);

            Color slashColor = Color.white;
            if (slashSprite != null)
            {
                slashColor = slashSprite.color;
                slashColor.a = 1f;
                slashSprite.color = slashColor;
            }

            attackHitbox.SetActive(true);

            float elapsed = 0f;
            while (elapsed < attackDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / attackDuration);

                attackHitbox.transform.localPosition = Vector3.Lerp(startLocalPos, endLocalPos, t);

                if (slashSprite != null)
                {
                    slashColor.a = 1f - t; // Desaparece gradualmente até 0
                    //slashColor.a = 1f - (t * t)
                    slashSprite.color = slashColor;
                }

                yield return null;
            }

            attackHitbox.SetActive(false);
            attackHitbox.transform.localPosition = startLocalPos;
        }
        else
        {
            yield return new WaitForSeconds(attackDuration);
        }

        yield return new WaitForSeconds(Mathf.Max(0f, attackCooldown - attackDuration));
        canAttack = true;
    }
}