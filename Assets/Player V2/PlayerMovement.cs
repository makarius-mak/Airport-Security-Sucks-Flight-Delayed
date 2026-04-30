using UnityEngine;

[RequireComponent(typeof(CharacterController))]

public class PlayerMovement : MonoBehaviour
{
    private Vector3 startScale;
    private CharacterController charact;
    private bool isCrouching = false, isRunning = false;
    private bool onGroundWhileCrouching = false;
    private float currentSpeed, currentFOV = 60;

    [Header("References")]
    public GameObject playerCamera;

    [Header("Movement settings")]
    public float movementSpeed = 4.2f;
    public float crouchingSpeed = 2f;
    public float runningSpeed = 5f;
    public bool canMove = true;
    public float jumpPower = 4.7f;
    public bool canJump = true;
    public float crouchHeight = 0.8f;
    public bool canCrouch = true;
    public bool canRun = true;
    public KeyCode crouchKey = KeyCode.LeftControl;
    public KeyCode runKey = KeyCode.LeftShift;

    [Header("Gravity Settings")]
    public Vector3 gravityDir = new Vector3(0, -9.81f, 0);
    public Vector3 gravityVelocity;
    public Vector3 currentVelocity;

    [Header("Camera options")]
    public float normalFOV = 60;
    public float crouchingFOV = 53.5f;
    public float runningFOV = 65;
    public bool cameraCanMove = true;
    public bool invertCamera = false;
    public bool cursorLocked = true;
    public float mouseSensitivity = 2f;
    public float maxLookAngle = 90f;

    [Header("Camera debug")]
    public float yaw, pitch;

    void Start()
    {
        startScale = this.transform.localScale;

        charact = this.GetComponent<CharacterController>();

        currentSpeed = movementSpeed;


    }

    void Update()
    {
        if (cameraCanMove)
        {
            yaw = transform.localEulerAngles.y + Input.GetAxis("Mouse X") * mouseSensitivity;

            if (!invertCamera)
            {
                pitch -= mouseSensitivity * Input.GetAxis("Mouse Y");
            }
            else
            {
                pitch += mouseSensitivity * Input.GetAxis("Mouse Y");
            }

            pitch = Mathf.Clamp(pitch, -maxLookAngle, maxLookAngle);

            transform.localEulerAngles = new Vector3(0, yaw, 0);
            playerCamera.transform.localEulerAngles = new Vector3(pitch, 0, 0);

            if (cursorLocked)
            {
                Cursor.lockState = CursorLockMode.Locked;
            }
            else
            {
                Cursor.lockState = CursorLockMode.None;
            }

        }

        Camera cam = playerCamera.GetComponent<Camera>();

        cam.fieldOfView = currentFOV;

        isCrouching = Input.GetKey(crouchKey);

        isRunning = Input.GetKey(runKey);

        if (isCrouching && canCrouch)
        {
            this.transform.localScale = new Vector3(startScale.x, crouchHeight, startScale.z);
            currentSpeed = crouchingSpeed;
            currentFOV = crouchingFOV;

            bool isInAir = !Physics.Raycast(new Vector3(this.transform.position.x, -crouchHeight + this.transform.position.y, this.transform.position.z), Vector3.down, out RaycastHit hit, 0.1f);
        }
        else
        {
            this.transform.localScale = new Vector3(startScale.x, startScale.y, startScale.z);
            if (!isRunning)
            {
                currentSpeed = movementSpeed;
                currentFOV = normalFOV;
            }

        }




        if (!isCrouching)
        {
            if (isRunning && canRun)
            {
                currentSpeed = runningSpeed;
                currentFOV = runningFOV;
            }
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        charact.Move(currentVelocity * 0.02f);

        if (canMove)
            currentVelocity = new Vector3(transform.forward.x * currentSpeed * Input.GetAxis("Vertical") + transform.right.x * currentSpeed * Input.GetAxis("Horizontal") + gravityVelocity.x, gravityVelocity.y, transform.forward.z * currentSpeed * Input.GetAxis("Vertical") + transform.right.z * currentSpeed * Input.GetAxis("Horizontal") + gravityVelocity.z);
        else
        {
            currentVelocity = new Vector3(gravityVelocity.x, gravityVelocity.y, gravityVelocity.z);
        }

        if (!charact.isGrounded)
        {
            gravityVelocity += gravityDir * Time.deltaTime;
        }
        else
        {
            gravityVelocity = Vector3.zero;
        }

        if (Input.GetKey(KeyCode.Space))
        {
            if (charact.isGrounded && canJump)
            {
                gravityVelocity += new Vector3(0, jumpPower, 0);
            }
        }
    }
}
