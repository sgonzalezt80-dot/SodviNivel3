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
    Animator animator; 

    [SerializeField] private float attackColdown; 
    private float attackTimer; 

    void Awake()
    {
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

    void handleParry()
    {
        InputAction parryAction = playerInput.actions["Parry"]; 

        Ray ray = new Ray(transform.position, transform.forward); 

        RaycastHit hit; 
        //Physics.SphereCast(ray, radiusRaycast, out hit, 10f, layerMask);

        if(Physics.SphereCast(ray, radiusRaycast, out hit, radiusRaycast, layerMask))
        {
            //Debug.Log("Parry!!!");
        }
    }
    void handleAttack()
    {
        InputAction attackAction = playerInput.actions["Attack"];
        attackTimer += Time.deltaTime; 
        if (attackAction.WasPressedThisFrame() && attackTimer >= attackColdown)
        {
            attackTimer = 0; 
            animator.SetTrigger("Attack");
        }
    }
    void OnDrawGizmos()
    {
        Gizmos.color = Color.green; 
        Gizmos.DrawWireSphere(transform.position, radiusRaycast); 
    }

    void updateAnimations()
    {
        animator.SetBool("canDash", canDash); 
    }
}
