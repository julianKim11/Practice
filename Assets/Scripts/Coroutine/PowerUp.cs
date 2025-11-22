using UnityEngine;
using System.Collections;

public class PowerUp : MonoBehaviour
{
    bool hasPower = false;
    float delay = 5f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && !hasPower)
        {
            StartCoroutine(ActiveSuperPower(delay));
        }
    }
    IEnumerator ActiveSuperPower(float delay)
    {
        hasPower = true;
        Debug.Log("Super Power Activated");

        yield return new WaitForSeconds(delay);

        Debug.Log("Super Power Deactivated");
        hasPower = false;
    }
}