using System.Collections.Generic;
using UnityEngine;

public class SpriteRayChecker : MonoBehaviour
{
    public float rayDistance = 1f; // distance to check for neighboring sprites
    public LayerMask spriteLayer; // set to your puzzle sprites layer

    // Call this to check neighbors
    public List<Tile> CheckFixedNeighbors()
    {
        List<Tile> fixedNeighbors = new List<Tile>();

        Vector2[] directions = new Vector2[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

        foreach (Vector2 dir in directions)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, rayDistance, spriteLayer);
            if (hit.collider != null)
            {
                Tile neighborTile = hit.collider.GetComponent<Tile>();
                if (neighborTile != null && neighborTile.fixedPos) // check fixedPos instead of isFixed
                {
                    fixedNeighbors.Add(neighborTile);
                }
            }
        }

        return fixedNeighbors;
    }

    private void OnDrawGizmos()
    {
        Vector2[] directions = new Vector2[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        Gizmos.color = Color.red;
        foreach (Vector2 dir in directions)
        {
            Gizmos.DrawLine(transform.position, (Vector2)transform.position + dir * rayDistance);
        }
    }
}
