using UnityEngine;


public class HandleParry : MonoBehaviour
{
    [SerializeField] private BoxCollider parryCollider;

    void Awake()
    {
        parryCollider.enabled = false;  
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log("Parry"); 
        }
    }
    void parryEnableCollider()
    {
        parryCollider.enabled = true; 
    }
    void parryDisableCollider()
    {
        parryCollider.enabled = false; 
    }
}
