using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fire : MonoBehaviour
{
    public ParticleSystem fireEffect; // Ссылка на систему частиц (огонь)
    private Collider fireCollider;   // Коллайдер огня

    public float activeDuration = 5f; // Время, когда огонь включен
    public float inactiveDuration = 3f; // Время, когда огонь выключен

    private bool isActive = true;    // Состояние огня (включен/выключен)
    private float timer;            // Таймер отсчёта

    void Start()
    {
        fireCollider = GetComponent<Collider>();
        timer = activeDuration; // Устанавливаем начальное время
        UpdateFireState();
    }

    void Update()
    {
        timer -= Time.deltaTime; // Отсчитываем время

        if (timer <= 0)
        {
            isActive = !isActive; // Переключаем состояние огня
            timer = isActive ? activeDuration : inactiveDuration; // Устанавливаем новый таймер
            UpdateFireState(); // Обновляем состояние огня
        }
    }

    void UpdateFireState()
    {
        if (isActive)
        {
            // Включаем частички и коллайдер
            if (fireEffect != null)
            {
                fireEffect.Play();
            }
            if (fireCollider != null)
            {
                fireCollider.enabled = true;
            }
        }
        else
        {
            // Выключаем частички и коллайдер
            if (fireEffect != null)
            {
                fireEffect.Stop();
            }
            if (fireCollider != null)
            {
                fireCollider.enabled = false;
            }
        }
    }
}
