using UnityEngine;
using UnityEngine.InputSystem;

public class HandleAttack : MonoBehaviour
{
    
    [SerializeField] private BoxCollider attackCollider;
    void Awake()
    {
        //attackCollider = GetComponent<BoxCollider>(); 
        attackCollider.enabled = false; 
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
