using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI textoTiempo;
    float tiempoInicio;
    // Start is called before the first frame update
    void Start()
    {
        tiempoInicio = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        textoTiempo.text = "Tiempo: " + (int)(Time.time - tiempoInicio) + " s";
    }
}
