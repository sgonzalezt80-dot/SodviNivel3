using System.Collections;
using Unity.Android.Gradle.Manifest;
using UnityEngine;
using UnityEngine.InputSystem;

public class ExtraMovement : MonoBehaviour
{
    private bool canDash = true;
    [SerializeField] private float dashTime;
    [SerializeField] private float dashSpeed;  
    [SerializeField] private float dashCooldown; 
    [SerializeField] private float radiusRaycast; 
    [SerializeField] private LayerMask layerMask;  
    PlayerInput playerInput; 
    PlayerMovement bassicMovement;
    CharacterController controller; 
    Animator animator; 

    [SerializeField] private float attackColdown;
    [SerializeField] private float parryColdown; 
    private float attackTimer; 
    private float parryTimer; 

    void Awake()
    {   
        controller = GetComponent<CharacterController>(); 
        bassicMovement = GetComponent<PlayerMovement>(); 
        playerInput = GetComponent<PlayerInput>();
        animator = GetComponent<Animator>();
        //attackCollider = GetComponent<BoxCollider>(); 
    }
    void Update()
    {
        handleDash(); 
        handleParry(); 
        updateAnimations();  
        handleAttack(); 
    }
    public void handleDash()
    {
        InputAction dashAction = playerInput.actions["Dash"];
        if (dashAction.WasPressedThisFrame() && canDash)
        {    
            //animator.SetTrigger("CanDash");
            StartCoroutine(Dash());
        }
    }

    IEnumerator Dash()
    {   
        canDash = false;
        float startTime = Time.time; 
        float origGravity = bassicMovement.gravity; 
        bassicMovement.gravity = 0f; 

        animator.SetBool("IsRunning", false); 
        animator.SetTrigger("CanDash");

        while(Time.time < startTime + dashTime)
        {
            bassicMovement.controller.Move(bassicMovement.movingController() * dashSpeed * Time.deltaTime);
            //controller.Move(movingController() * totalSpeed * Time.deltaTime);
            //animator.SetBool("canDash", canDash); 
            yield return null;
        } 
        
        bassicMovement.gravity = origGravity; 
        yield return new WaitForSeconds(dashCooldown);
        canDash = true; 
    }

    void handleAttack()
    {
        InputAction attackAction = playerInput.actions["Attack"];
        attackTimer += Time.deltaTime; 
        if (attackAction.WasPressedThisFrame() && attackTimer >= attackColdown && controller.isGrounded)
        {
            attackTimer = 0; 
            animator.SetTrigger("Attack");
        }
    }
    
    void handleParry()
    {
        InputAction parryAction = playerInput.actions["Parry"]; 
        parryTimer += Time.deltaTime;
        if (parryAction.WasPressedThisFrame() && parryTimer >= parryColdown &&  controller.isGrounded)
        {
            parryTimer = 0;
            animator.SetTrigger("Parry");
        }
    }

    void updateAnimations()
    {
        animator.SetBool("canDash", canDash); 
    }
}
