using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DvigObj : MonoBehaviour
{
 
    public float pushForce = 5f; // Сила толчка

    void OnCollisionStay(Collision collision)
    {
        // Проверяем, есть ли у объекта тег "Friendly"
        if (collision.gameObject.CompareTag("Friendly"))
        {
            // Направление толчка: от игрока к объекту
            Vector3 pushDirection = collision.transform.position - transform.position;
            pushDirection.y = 0; // Убираем влияние на вертикальную ось

            // Применяем силу толчка к объекту
            Rigidbody objectRigidbody = collision.gameObject.GetComponent<Rigidbody>();
            if (objectRigidbody != null)
            {
                objectRigidbody.AddForce(pushDirection.normalized * pushForce, ForceMode.Impulse);
            }
        }
    }
}

 
