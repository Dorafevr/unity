using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallObj : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 initialPosition; // Ќачальна€ позици€ объекта

    void Start()
    {
        rb = GetComponent<Rigidbody>();
       

        rb.isKinematic = false; // ќбъект сразу готов к падению
        initialPosition = transform.position; // —охран€ем начальную позицию
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground")) // ”бедитесь, что тег земли Ч "Ground"
        {
          // Debug.Log("ќбъект упал на землю: " + gameObject.name);
            StartCoroutine(ResetPosition()); // —брасываем объект на начальную позицию
        }
    }

    private IEnumerator ResetPosition()
    {
        yield return new WaitForSeconds(2f); // ќжидание перед сбросом
        rb.isKinematic = true; // ќстанавливаем движение
        transform.position = initialPosition; // —брасываем позицию объекта
        rb.velocity = Vector3.zero; // —брасываем скорость
        rb.angularVelocity = Vector3.zero; // —брасываем вращение
        yield return new WaitForEndOfFrame(); // ∆дЄм один кадр перед включением физики
        rb.isKinematic = false; // ¬ключаем движение дл€ нового цикла падени€
        Debug.Log("ќбъект возвращЄн на начальную позицию: " + gameObject.name);
    }
}
