using System.Collections;
using System.Collections.Generic;
using UnityEngine;
 
public class PlayerController : MonoBehaviour
{
    [Header("Base setup")]
    public float walkingSpeed = 7.5f;
    public float runningSpeed = 11.5f;
    public float jumpSpeed = 8.0f;
    public float gravity = 20.0f;
    public float lookSpeed = 2.0f;
    public float lookXLimit = 45.0f;
 
    [SerializeField] CharacterController characterController;
    Vector3 moveDirection = Vector3.zero;
    float rotationX = 0;
 
    [HideInInspector]
    public bool canMove = true;
 
    [SerializeField]
    private float cameraYOffset = 0.4f;
    [SerializeField] GameObject Player;
    private Camera playerCamera;  // will be set in Start
 
    private Alteruna.Avatar _avatar;

    private bool cameraLocked = false;

    [SerializeField] Animator animator;
 
    void Start()
    {
        _avatar = GetComponent<Alteruna.Avatar>();
 
        if (!_avatar.IsMe)
            return;
        
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        // try to grab a camera attached under the Player object, fallback to main camera
        if (Player != null)
        {
            Transform camT = Player.transform.Find("Body/Camera");
            if (camT != null)
                playerCamera = camT.GetComponent<Camera>();
        }
        if (playerCamera == null)
            playerCamera = Camera.main;

        if (playerCamera != null)
        {
            // don't override the camera's position that you set in the editor;
            // just parent it so it moves with the player.  if you still want a
            // consistent vertical offset you can tweak the `cameraYOffset` on
            // the camera's localPosition in the inspector instead.
            playerCamera.transform.SetParent(transform);
            
            // optional: maintain a fixed local offset instead of resetting
            // the world position.  uncomment if needed:
            // Vector3 local = playerCamera.transform.localPosition;
            // playerCamera.transform.localPosition = new Vector3(local.x, cameraYOffset, local.z);
        }

        
        // Lock cursor
    }
 
    void Update()
    {
        if (!_avatar.IsMe)
            return;
        
        bool isRunning = false;
 
        // Press Left Shift to run
        isRunning = Input.GetKey(KeyCode.LeftShift);
 
        // We are grounded, so recalculate move direction based on axis
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);
 
        float curSpeedX = canMove ? (isRunning ? runningSpeed : walkingSpeed) * Input.GetAxis("Vertical") : 0;
        float curSpeedY = canMove ? (isRunning ? runningSpeed : walkingSpeed) * Input.GetAxis("Horizontal") : 0;
        float movementDirectionY = moveDirection.y;
        moveDirection = (forward * curSpeedX) + (right * curSpeedY);
 
        if (Input.GetButton("Jump") && canMove && characterController.isGrounded)
        {
            moveDirection.y = jumpSpeed;
        }
        else
        {
            moveDirection.y = movementDirectionY;
        }
 
        if (!characterController.isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }
 
        // Move the controller
        characterController.Move(moveDirection * Time.deltaTime);
 
        // Player and Camera rotation
        if (canMove && playerCamera != null)
        {
            rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
            playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
            transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * lookSpeed, 0);
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if(cameraLocked)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                cameraLocked = false;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                cameraLocked = true;
            }
        }
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Teleporter"))
        {
            Debug.Log("Collided with Teleporter");
            animator.SetBool("TeleportTriggered", true);
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Teleporter"))
        {
            animator.SetBool("TeleportTriggered", false);
        }
    }
}