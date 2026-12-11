using System;
using System.Collections;
using NUnit.Framework;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{ 
    [SerializeField] float movementSpeed = 15f;
    [SerializeField] float sprintMultiplier = 1.5f; 
    [SerializeField] public float gravity = -50f;
    [SerializeField] float jumpHeight = 4f;
    [SerializeField] private Transform modelTransform; 
    float verticalVelocity; 
    float totalSpeed;

    PlayerInput playerInput;
    public CharacterController controller;
    //
    Vector3 move; 
    ExtraMovement additionalMoves; 

    private Animator animator; 
    private bool isMoving;
    private bool isRunning;   
    private bool isGrounded; 
  
    void Awake()
    {
        playerInput = GetComponent<PlayerInput>(); 
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        handleMovement();
        handleJumping(); 
        //additionalMoves.handleDash();
        updateAnimations(); 
    }

    void handleMovement()
    {
        Vector2 inputValue = playerInput.actions["Locomotion"].ReadValue<Vector2>();
        //InputAction dashAction = playerInput.actions["Dash"];
        InputAction sprintAction = playerInput.actions["Sprint"]; 
        
        totalSpeed = movementSpeed;
        if (sprintAction.IsPressed())
        {
            totalSpeed = totalSpeed * sprintMultiplier;
            isRunning = true; 
        }
        else
        {
            isRunning = false;
        }

        isMoving = inputValue.magnitude > 0.1f; 
        
        
        controller.Move(movingController()* totalSpeed * Time.deltaTime);
    }

    public Vector3 movingController()
    {
        Vector2 inputValue = playerInput.actions["Locomotion"].ReadValue<Vector2>();

        Vector3 cameraRight = Camera.main.transform.right;
        cameraRight.y = 0f;
        Vector3 cameraForward = Camera.main.transform.forward;
        cameraForward.y = 0f;

        Vector3 motion = cameraRight * inputValue.x + cameraForward * inputValue.y;
        //motion.y = verticalVelocity / movementSpeed; 

        if(motion.magnitude > 0.1f)
        {
            Quaternion targetRotain = Quaternion.LookRotation(motion); 
            modelTransform.rotation = Quaternion.Slerp(modelTransform.rotation, targetRotain, 15f * Time.deltaTime); 
        }
        Vector3 velocity = motion; 
        velocity.y = verticalVelocity / movementSpeed;

        return velocity;
    }

    void handleJumping()
    {   
        InputAction jumpAction = playerInput.actions["Jump"];

        if (controller.isGrounded)
        {   
            verticalVelocity = -2f;
            if (jumpAction.WasPressedThisFrame())
            {
                animator.SetTrigger("Jump"); 
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
    }

    void updateAnimations()
    {
        animator.SetBool("IsMoving", isMoving); 
        animator.SetBool("IsRunning", isRunning && isMoving);
        animator.SetBool("IsGrounded", controller.isGrounded); 

    }
}
