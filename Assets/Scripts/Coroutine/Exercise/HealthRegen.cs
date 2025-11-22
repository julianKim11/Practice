using System.Collections;
using UnityEngine;

public class HealthRegen : MonoBehaviour
{
    private int maxLife = 100;
    private int life = 100;
    public int Life
    {
        get { return life; }
        set { life = value; }
    }
    Coroutine regenCoroutine;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TakeDamage(10);
        }
    }

    void TakeDamage(int damage)
    {
        Life -= damage;
        Debug.Log("Damage Taken. HP: " + life);

        if (regenCoroutine != null)
        {
            StopCoroutine(regenCoroutine);
        }

        regenCoroutine = StartCoroutine(Regen());
    }
    IEnumerator Regen()
    {
        /*
        wait for 3 seconds before starting regeneration if no damage is taken
        the stopcoroutine kill the process before this wait ends
        */
        yield return new WaitForSeconds(3f);

        Debug.Log("Starting Regeneration...");

        //while life is less than maxLife, heal 5 HP every second
        while (Life < maxLife)
        {
            life += 1;

            if (life > maxLife)
            {
                life = maxLife;
            }
            //wait 1 second between each heal
            yield return new WaitForSeconds(1f);
        }

        Debug.Log("Regeneration Complete. HP: " + life);
        //Clear the coroutine reference when done
        regenCoroutine = null;  
    }
}
/*
Ejercicio 3: Regeneración de Salud (Cooldown)

Objetivo: Un sistema que cure al jugador si no recibe daño por un tiempo.

Crea una variable int vida = 50;.
Si presionas la Barra Espaciadora, recibes daño (vida -= 10) y muestras la vida en consola.
El Reto: Si pasan 3 segundos sin que presiones la barra espaciadora, la vida 
debe empezar a subir sola (vida += 5) cada segundo hasta llegar a 100.

Pista: Necesitarás una corrutina llamada Regenerar() que se detiene (StopCoroutine) 
si recibes daño y se reinicia si dejas de recibirlo.
 */
