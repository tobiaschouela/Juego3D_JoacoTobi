using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI textoContador;

    void Update()
    {
        if (textoContador != null)
        {
            textoContador.text = $"Recolectados: {InteractiveArea.totalRecolectados}";
        }
    }
}
