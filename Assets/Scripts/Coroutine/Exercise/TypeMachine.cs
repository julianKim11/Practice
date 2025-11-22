using UnityEngine;
using System.Collections;
using TMPro;

public class TypeMachine : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string message = "";

    void Start()
    {
        StartCoroutine(Typing());
    }
    IEnumerator Typing()
    {
        foreach (char letter in message.ToCharArray())
        {
            textComponent.text += letter;
            yield return new WaitForSeconds(0.1f);
        }
    }
}
/*
Ejercicio 2: Efecto de Máquina de Escribir (RPG Text)

Objetivo: Mostrar un texto letra por letra, como en los diálogos de Zelda o Pokémon.

Necesitarás usar TMPro (TextMeshPro) o el texto legacy de Unity.
Crea una variable string mensaje = "Hola viajero...";.
Crea una corrutina que recorra el string usando un bucle foreach o for.
En cada vuelta del bucle, agrega una letra al componente de Texto y espera 0.1f segundos.
*/