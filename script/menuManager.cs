using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject menuPanel; // Панель меню
    [SerializeField] private string menuSceneName = "menu"; // Имя сцены меню (по умолчанию "menu")

    private bool isMenuActive = false; // Состояние меню

    void Start()
    {
        // Скрыть меню при старте
        menuPanel.SetActive(false);
    }

    void Update()
    {
        // Открытие/закрытие меню по кнопке Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMenu();
        }
    }

    // Включить/выключить меню
    public void ToggleMenu()
    {
        isMenuActive = !isMenuActive;
        menuPanel.SetActive(isMenuActive);

        // Остановка игры при открытом меню
        Time.timeScale = isMenuActive ? 0 : 1;
    }

    // Переход на другую сцену
    public void LoadMenuScene()
    {
        Time.timeScale = 1; // Возобновить игру перед сменой сцены
        if (!string.IsNullOrEmpty(menuSceneName)) // Проверка, чтобы имя сцены было указано
        {
            SceneManager.LoadScene(menuSceneName); // Загрузить указанную сцену
        }
        else
        {
            Debug.LogError("Имя сцены не указано!");
        }
    }
}