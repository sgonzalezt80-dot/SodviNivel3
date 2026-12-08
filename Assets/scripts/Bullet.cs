using UnityEngine;

public class Bullet : MonoBehaviour
{   
    [SerializeField] private float bulletSpeed; 
    void Update()
    {
        transform.position += Vector3.left * bulletSpeed * Time.deltaTime;    
        
    }
}
