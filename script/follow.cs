using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class follow : MonoBehaviour
{
    [SerializeField] Transform target;  // The object (character) the camera will follow
    [SerializeField] Vector3 offset = new Vector3(0, 5, -10); // Offset from the character
    [SerializeField] float followSpeed = 5f; // How smoothly the camera follows

    void LateUpdate()
    {
        if (target != null) // Ensure the target is assigned
        {
            
            Vector3 desiredPosition = target.position + offset;
 
            transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);
 
            transform.LookAt(target);
        }
    }
}
