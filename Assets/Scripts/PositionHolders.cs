using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PositionHolders : MonoBehaviour
{
    public int PositionId;

    private Collider2D myCollider;
    private Collider2D col;

    void Awake()
    {
        // myCollider = GetComponent<Collider2D>();
        col = GetComponent<Collider2D>();
    }

    //void OnTriggerStay2D(Collider2D other)
    //{
    //    // Check if object contains a Tile script
    //    Tile tile = other.GetComponent<Tile>();
    //    if (tile == null) return;

    //    // Calculate overlap percentage
    //    float overlapPercent = GetOverlapPercentage(myCollider, other);

    //    if (overlapPercent >= 0.50f)
    //    {
    //        Debug.Log("Tile overlapping >95% with PositionHolder: " + PositionId);

    //        // You can trigger "correct placement" here
    //        // tile.IsCorrectlyPlaced = true;
    //    }
    //    else
    //    {
    //        // tile.IsCorrectlyPlaced = false;
    //    }
    //}

    //private void OnTriggerStay2D(Collider2D other)
    //{
    //    Tile tile = other.GetComponent<Tile>();
    //    if (tile == null) return;

    //    // If tile overlaps this slot 95%
    //    float overlapPercent = GetOverlapPercentage(col, other);
    //    if (overlapPercent >= 0.50f)
    //    {
    //        if (tile.TileId == PositionId)
    //        {
    //            // Correct tile → Lock it
    //            //tile.LockTile();
    //            Debug.Log("position equal");
    //        }
    //    }
    //}

    float GetOverlapPercentage(Collider2D a, Collider2D b)
    {
        // intersection area
        Bounds intersection = GetIntersection(a.bounds, b.bounds);

        float intersectionArea = intersection.size.x * intersection.size.y;
        float myArea = a.bounds.size.x * a.bounds.size.y;

        if (myArea == 0) return 0;

        return intersectionArea / myArea;
    }

    Bounds GetIntersection(Bounds a, Bounds b)
    {
        if (!a.Intersects(b))
            return new Bounds(Vector3.zero, Vector3.zero);

        float xMin = Mathf.Max(a.min.x, b.min.x);
        float xMax = Mathf.Min(a.max.x, b.max.x);
        float yMin = Mathf.Max(a.min.y, b.min.y);
        float yMax = Mathf.Min(a.max.y, b.max.y);

        Vector3 size = new Vector3(xMax - xMin, yMax - yMin, 1);
        Vector3 center = new Vector3(xMin + size.x / 2, yMin + size.y / 2, 0);

        return new Bounds(center, size);
    }
}



