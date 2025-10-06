using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunOfCristals : MonoBehaviour
{
    public GameObject crystalPrefab;    
    public Transform firePoint;          
    public float fireInterval = 2f;     
    public float crystalSpeed = 10f;    // Скорость кристалла

    private float fireTimer = 0f;       // Таймер для стрельбы

    void Update()
    {
        fireTimer -= Time.deltaTime; // Отсчитываем время

        if (fireTimer <= 0)
        {
            ShootCrystal(); // Стреляем кристаллом
            fireTimer = fireInterval; // Сбрасываем таймер
        }
    }

    void ShootCrystal()
    {
        // Создаём кристалл в точке выстрела
        GameObject crystal = Instantiate(crystalPrefab, firePoint.position, firePoint.rotation);

        // Добавляем движение кристаллу
        Rigidbody rb = crystal.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = firePoint.forward * crystalSpeed; // Направление вперёд от точки выстрела
        }

        // Уничтожаем кристалл через 5 секунд, чтобы не засорять сцену
        Destroy(crystal, 2f);
    }
}
