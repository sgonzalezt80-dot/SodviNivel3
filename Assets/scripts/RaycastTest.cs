using UnityEngine;

public class RaycastTest : MonoBehaviour
{
    //private float rotationSpeed = 25f;

    [SerializeField] private LayerMask whatToDetect; 
    void Update()
    {
        //transform.Rotate(new Vector3(0f, rotationSpeed * Time.deltaTime, 0f)); 

        float maxDistance = 30f; 
        RaycastHit[] hits; 
        Ray ray = new Ray(transform.position, transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * maxDistance, Color.green);

        hits = Physics.RaycastAll(ray);

        foreach(RaycastHit hit in hits)
        {
            hit.transform.gameObject.GetComponent<MeshRenderer>().material.color = Color.red; 
        }  
        /*
        if (Physics.Raycast(ray, out hit, maxDistance, whatToDetect, QueryTriggerInteraction.Ignore))
        {
            hit.transform.gameObject.GetComponent<MeshRenderer>().material.color = Color.red; 
        }
        */
    }

    
}
