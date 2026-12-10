using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CharacterMovement : MonoBehaviour
{
    [Header("Inputs")]
    private float xInput;
    private float yInput;
    private bool isAiming;
    private bool isThrowing;
    private bool hasAxe;
    private bool reloadScene;

    [Header("Component")]
    private CharacterController characterController;
    [SerializeField] private Transform cameraTransform;
    private Animator animator;
    [SerializeField] GameObject axe;
    private Rigidbody axeRB;
    private Weapon axeWeapon;


    [Header("Movement Settings")]
    [Range(0f, 5f)]
    [SerializeField] float movementSpeed = 5f;
    [Range(0f, 10f)]
    [SerializeField] float rotationSpeed = 0.1f;

    [SerializeField] float verticalVelocity = 0f;
    [SerializeField] float gravity = -9.8f;

    Vector3 moveDirection;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        axeRB = axe.GetComponent<Rigidbody>();
        axeWeapon = axe.GetComponent<Weapon>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        hasAxe = true;
        animator.SetBool("hasAxe", hasAxe);
    }

    private void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        xInput = input.x;
        yInput = input.y;
    }

    private void OnAim(InputValue value)
    {
        isAiming = value.isPressed;
    }

    void OnAttack(InputValue value)
    {
        isThrowing = value.isPressed;
    }

    void OnReload(InputValue Value)
    {
        reloadScene = Value.isPressed;
    }

    void Update()
    {
        MoveAndRotate();
        ApplyGravity();
        AxeAimAnimation();
        AxeThrowAnimation();
        //Debug.Log($"X Input: {xInput}, Y Input: {yInput}");
        //Debug.Log($"Is Aiming: {isAiming}");
        animator.SetBool("hasAxe", hasAxe);

        //Debug.Log("reloadScene: " + reloadScene);
        if (reloadScene)
        {
            SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name);
            reloadScene = false;
        }
    }        

    void MoveAndRotate()
    {
        //camera direction
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        //camera relative movement
        moveDirection = forward * yInput + right * xInput;

        characterController.Move(moveDirection * movementSpeed * Time.deltaTime);

        //Rotate character to face movement direction
        if (moveDirection.sqrMagnitude > 0.01f)
        {
            Vector3 targetDirection = cameraTransform.forward;
            targetDirection.y = 0f;

            Quaternion targetRotation = Quaternion.LookRotation(targetDirection);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        animator.SetFloat("X", xInput, 0.1f, Time.deltaTime);
        animator.SetFloat("Y", yInput, 0.1f, Time.deltaTime);
    }

    void ApplyGravity()
    {
        if (characterController.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f; // Small negative value to keep the character grounded
        }

        verticalVelocity += gravity * Time.deltaTime;

        characterController.Move(Vector3.up * verticalVelocity * Time.deltaTime);
    }

    void AxeAimAnimation()
    {
        animator.SetBool("IsAiming", isAiming);
    }

    void AxeThrowAnimation()
    {
        animator.SetBool("IsThrowing", isThrowing);
    }

    public void Throw()
    {
        Debug.Log("Throwing axe!");

        hasAxe = false;
        axeRB.transform.parent = null; // Detach the axe from the player
        axeWeapon.activated = true;
        axeRB.isKinematic = false;
        axeRB.transform.eulerAngles = new Vector3(0, -90 + transform.eulerAngles.y, 0);
        axeRB.AddForce(cameraTransform.forward * 30f, ForceMode.Impulse);
        
    }
}
