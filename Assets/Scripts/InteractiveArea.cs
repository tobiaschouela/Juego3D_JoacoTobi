using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractiveArea : MonoBehaviour
{
    // Contador estático compartido entre todos los coleccionables
    public static int totalRecolectados = 0;

    private void OnTriggerEnter(Collider other)
    {
        // Debug para ver qué objeto está tocando el trigger
        Debug.Log("Trigger tocado por: " + other.tag);

        // Verificar que quien entró al trigger es el jugador
        if (other.CompareTag("Player"))
        {
            totalRecolectados++;
            Debug.Log("Objetos recolectados: " + totalRecolectados);

            // Destruir este objeto al ser recolectado
            Destroy(gameObject);
        }
    }
}
