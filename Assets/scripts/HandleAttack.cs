using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class HandleAttack : MonoBehaviour
{
    [SerializeField] private BoxCollider attackCollider;
    //[SerializeField] private BoxCollider parryCollider; 

    void Awake()
    {
        //attackCollider = GetComponent<BoxCollider>(); 
        attackCollider.enabled = false; 
        //parryCollider.enabled = false; 
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log("Attack"); 
        }
    }
    void enableCollider()
    {
        attackCollider.enabled = true; 
    }
    void disableCollider()
    {
        attackCollider.enabled = false; 
    }
    
}
