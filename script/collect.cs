using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class collect : MonoBehaviour
{
    public int collectedItems = 0;  // Количество собранных предметов
    public Text itemCountText;  // UI элемент для отображения количества собранных предметов

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, что объект — это предмет для сбора
        if (other.CompareTag("Colect"))
        {
            collectedItems++;  // Увеличиваем количество собранных предметов
            UpdateItemCountUI();  // Обновляем UI
            Destroy(other.gameObject);  // Удаляем собранный предмет из мира
        }
    }

   
    private void UpdateItemCountUI()
    {
        itemCountText.text = collectedItems.ToString();
    }
}
