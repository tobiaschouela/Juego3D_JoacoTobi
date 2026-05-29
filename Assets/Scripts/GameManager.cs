using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class GameManager : MonoBehaviour
{
    [Header("Configuración del Timer")]
    public float timer = 60f;

    private UImanager uiManager;
    private bool timerActivo = true;

    private void Awake()
    {
        uiManager = FindObjectOfType<UImanager>();
    }

    private void Update()
    {
        if (!timerActivo) return;

        // Restar tiempo frame a frame
        timer -= Time.deltaTime;

        // Enviar valor procesado al UIManager
        uiManager.UpdateTimer(timer);

        // Detener el timer al llegar a 0
        if (timer <= 0f)
        {
            timer = 0f;
            timerActivo = false;
            Debug.Log("¡Tiempo agotado!");
        }
    }
}
