using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractiveArea : MonoBehaviour

{
    // Variable entera para el puntaje
    private int score;

    private UImanager uiManager;

    private void Awake()
    {
        // Almacenar referencia del UIManager
        uiManager = FindObjectOfType<UImanager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger tocado por: " + other.tag);

        // Detectar colisión con objeto de Tag "Collectible"
        if (other.CompareTag("Collectible"))
        {
            score++;
            Debug.Log("Score actual: " + score);

            // Actualizar el texto en pantalla mediante UIManager
            uiManager.UpdateScore(score);

            // Destruir el coleccionable al ser recolectado
            Destroy(other.gameObject);
        }
    }
}
