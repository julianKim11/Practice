using UnityEngine;
using System.Collections;

public class SmoothMovement : MonoBehaviour
{
    public Vector3 target = new Vector3(5, 0, 0);
    float duration = 2f;

    void Start()
    {
        StartCoroutine(ObjectMove());
    }
    IEnumerator ObjectMove()
    {
        Vector3 initialPos = transform.position;
        float timePast = 0f;

        while (timePast < duration)
        {
            // Increment the time passed
            timePast += Time.deltaTime;
            // Lerp the position
            transform.position = Vector3.Lerp(initialPos, target, timePast / duration);
            // Wait for the next frame
            yield return null;
        }

        // Ensure the final position is set
        transform.position = target;
        Debug.Log("Movement Completed");
    }
}