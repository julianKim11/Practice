using UnityEngine;
using System.Collections;

public class TrafficLight : MonoBehaviour
{
    public Material material;

    void Start()
    {
        material = GetComponent<Renderer>().material;
        StartCoroutine(Ex1());
    }

    IEnumerator Ex1()
    {
        while (true)
        {
            material.color = Color.green;
            yield return new WaitForSeconds(5f);
            material.color = Color.yellow;
            yield return new WaitForSeconds(2f);
            material.color = Color.red;
            yield return new WaitForSeconds(5f);
        }
    }
}
/*
Ejercicio 1: El Semáforo
Objetivo: Crear una corrutina que cambie el color de un 
objeto (GetComponent<Renderer>().material.color) en un ciclo infinito.

Paso 1: Poner el color en Verde.
Paso 2: Esperar 5 segundos.
Paso 3: Poner el color en Amarillo.
Paso 4: Esperar 2 segundos.
Paso 5: Poner el color en Rojo.
Paso 6: Esperar 5 segundos y repetir desde el paso 1.
Pista: Usa un bucle while(true) dentro de la corrutina.
*/