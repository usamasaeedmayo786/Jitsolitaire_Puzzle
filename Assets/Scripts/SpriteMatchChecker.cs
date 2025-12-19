using System.Collections.Generic;
using UnityEngine;

public class SpriteMatchChecker : MonoBehaviour
{
    public Transform spriteA;                 // The sprite to check
    public List<Vector3> targetPositions;     // List of Vector3 positions
    public float threshold = 0.01f;           // Distance required to "match"

    void Update()
    {
        Vector3 currentPos = spriteA.position;

        foreach (Vector3 pos in targetPositions)
        {
            if (Vector3.Distance(currentPos, pos) < threshold)
            {
                // Disable Sprite Renderer on sprite A
                SpriteRenderer srA = spriteA.GetComponent<SpriteRenderer>();
                if (srA != null)
                    srA.enabled = false;

                Debug.Log("Sprite A reached target position: " + pos);

                enabled = false; // Stop further checking
                break;
            }
        }
    }
}
