using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal.Profiling.Memory.Experimental;
using UnityEngine;

public class door : MonoBehaviour
{
    [SerializeField] private GameObject key; // Ссылка на ключ
    [SerializeField] private Collider doorCollider; // Коллайдер двери

    private void Update()
    {
        // Если ключ собран (уничтожен), уничтожаем дверь
        if (key == null)
        {
            Destroy(doorCollider.gameObject); // Убираем коллайдер
            Destroy(gameObject); // Уничтожаем саму дверь
        }
    }
}
