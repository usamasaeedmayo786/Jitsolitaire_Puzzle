////SwipeSwapController.cs
//using System.Collections;
//using System.Collections.Generic;
//using System.Linq;
//using UnityEngine;

//public class SwipeSwapController : MonoBehaviour
//{
//    public float swapDuration = 0.25f;
//    public LayerMask tileLayer;

//    private Camera cam;

//    // Input state
//    private Tile selectedTile;                 // Only for drag reference
//    private bool isDragging = false;
//    private bool isSwapping = false;

//    public bool IsTapped = false;

//    // Group data
//    public List<Tile> currentGroupTiles = null;

//    // Offset from grabbed tile (for dragging)
//    private Dictionary<Tile, Vector3> groupOffsets;

//    // ✅ EACH TILE'S SAVED START POSITION
//    private Dictionary<Tile, Vector3> selectedStartPositions;

//    void Awake()
//    {
//        cam = Camera.main;
//    }

//    void Update()
//    {
//        if (Input.touchCount > 0)
//        {
//            IsTapped = false;
//            Touch t = Input.GetTouch(0);
//            HandleInput(t.position, t.phase);
//        }
//        else
//        {
//            IsTapped = true;

//            if (Input.GetMouseButtonDown(0))
//                HandleInput(Input.mousePosition, TouchPhase.Began);
//            else if (Input.GetMouseButton(0))
//                HandleInput(Input.mousePosition, TouchPhase.Moved);
//            else if (Input.GetMouseButtonUp(0))
//                HandleInput(Input.mousePosition, TouchPhase.Ended);
//        }
//    }

//    void HandleInput(Vector3 screenPos, TouchPhase phase)
//    {
//        if (isSwapping) return;

//        Vector3 worldPos = cam.ScreenToWorldPoint(screenPos);
//        worldPos.z = 0f;

//        // ---------------- BEGIN ----------------
//        if (phase == TouchPhase.Began)
//        {
//            RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero, 100f, tileLayer);
//            if (hit.collider == null) return;

//            Tile tile = hit.collider.GetComponent<Tile>();
//            if (tile == null) return;

//            selectedTile = tile;
//            selectedTile.selectedOffset = tile.transform.position - worldPos;

//            isDragging = true;

//            PrepareGroupMovement(tile);

//            // Bring group to front
//            foreach (var t in currentGroupTiles)
//            {
//                SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
//                if (sr != null)
//                    sr.sortingOrder = 10;
//            }

//            // Update groups
//            tile.DetectNeighborTiles();
//            foreach (var item in PictureShufle.instance.children)
//                item.GetComponent<Tile>().DetectNeighborTiles();
//        }

//        // ---------------- DRAG ----------------
//        else if (phase == TouchPhase.Moved && isDragging && selectedTile != null)
//        {
//            Vector3 dragPos = worldPos + selectedTile.selectedOffset;

//            foreach (var t in currentGroupTiles)
//                t.transform.position = dragPos + groupOffsets[t];
//        }

//        // ---------------- RELEASE ----------------
//        else if ((phase == TouchPhase.Ended || phase == TouchPhase.Canceled) && isDragging)
//        {
//            isDragging = false;

//            // Reset sorting order
//            foreach (var t in currentGroupTiles)
//            {
//                SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
//                if (sr != null)
//                    sr.sortingOrder = 0;
//            }

//            // 🔥 GROUP SWAP (BASED ON EACH TILE)
//            if (TryGroupSwapOnOverlap50())
//                return;

//            StartCoroutine(MoveBackIfNoSwap());
//        }
//    }

//    // -------------------------------------------------
//    // GROUP PREPARATION (SAVE ALL TILE START POSITIONS)
//    // -------------------------------------------------
//    void PrepareGroupMovement(Tile tile)
//    {
//        currentGroupTiles = new List<Tile>();
//        groupOffsets = new Dictionary<Tile, Vector3>();
//        selectedStartPositions = new Dictionary<Tile, Vector3>();

//        if (tile.groupID != -1)
//        {
//            foreach (var t in FindObjectsOfType<Tile>())
//            {
//                if (t.groupID == tile.groupID)
//                {
//                    currentGroupTiles.Add(t);
//                    groupOffsets[t] = t.transform.position - tile.transform.position;
//                    selectedStartPositions[t] = t.transform.position; // ✅ save slot
//                }
//            }
//            //foreach

//        }
//        else
//        {
//            currentGroupTiles.Add(tile);
//            groupOffsets[tile] = Vector3.zero;
//            selectedStartPositions[tile] = tile.transform.position;
//        }
//    }

//    // -------------------------------------------------
//    // GROUP SWAP BASED ON 50% OVERLAP (PER TILE)
//    // -------------------------------------------------

//    bool TryGroupSwapOnOverlap50()
//    {
//        if (currentGroupTiles == null || currentGroupTiles.Count == 0)
//            return false;

//        HashSet<Tile> usedTargets = new HashSet<Tile>();
//        HashSet<Tile> swappedGroupTiles = new HashSet<Tile>();
//        List<(Tile groupTile, Tile target)> swaps = new List<(Tile, Tile)>();

//        foreach (Tile groupTile in currentGroupTiles)
//        {
//            Collider2D colA = groupTile.GetComponent<Collider2D>();
//            if (colA == null) continue;

//            float areaA = colA.bounds.size.x * colA.bounds.size.y;

//            Collider2D[] hits = Physics2D.OverlapBoxAll(
//                colA.bounds.center,
//                colA.bounds.size,
//                0f,
//                tileLayer
//            );

//            Tile bestTarget = null;
//            float bestOverlap = 0f;

//            foreach (var hit in hits)
//            {
//                Tile other = hit.GetComponent<Tile>();

//                if (other == null ||
//                    currentGroupTiles.Contains(other) ||
//                    usedTargets.Contains(other))
//                    continue;

//                Bounds a = colA.bounds;
//                Bounds b = hit.bounds;

//                float overlapX = Mathf.Max(0, Mathf.Min(a.max.x, b.max.x) - Mathf.Max(a.min.x, b.min.x));
//                float overlapY = Mathf.Max(0, Mathf.Min(a.max.y, b.max.y) - Mathf.Max(a.min.y, b.min.y));

//                float overlapArea = overlapX * overlapY;

//                if (overlapArea > bestOverlap)
//                {
//                    bestOverlap = overlapArea;
//                    bestTarget = other;
//                }
//            }

//            // --- Handle swap or move back ---
//            if (bestTarget != null && bestOverlap >= areaA * 0.5f)
//            {
//                // Valid swap
//                swaps.Add((groupTile, bestTarget));
//                usedTargets.Add(bestTarget);
//                swappedGroupTiles.Add(groupTile);
//            }
//            else
//            {
//                // Less than 50% overlap → move back to start
//                if (selectedStartPositions.ContainsKey(groupTile))
//                    StartCoroutine(MoveTo(groupTile.transform, selectedStartPositions[groupTile], swapDuration));
//            }
//        }

//        // Execute valid swaps
//        foreach (var swap in swaps)
//        {
//            Vector3 groupSlot = selectedStartPositions[swap.groupTile];
//            Vector3 targetSlot = swap.target.transform.position;

//            StartCoroutine(MoveTo(swap.groupTile.transform, targetSlot, swapDuration));
//            StartCoroutine(MoveTo(swap.target.transform, groupSlot, swapDuration));
//        }

//        return swaps.Count > 0;
//    }




//    // -------------------------------------------------
//    // MOVE BACK IF NO SWAP
//    // -------------------------------------------------
//    IEnumerator MoveBackIfNoSwap()
//    {
//        foreach (var t in currentGroupTiles)
//            StartCoroutine(MoveTo(t.transform, selectedStartPositions[t], swapDuration));

//        yield return new WaitForSeconds(swapDuration);

//        currentGroupTiles = null;
//        groupOffsets = null;
//        selectedStartPositions = null;
//    }

//    // -------------------------------------------------
//    // MOVE COROUTINE
//    // -------------------------------------------------
//    IEnumerator MoveTo(Transform obj, Vector3 target, float duration)
//    {
//        Vector3 start = obj.position;
//        float t = 0f;

//        duration = Mathf.Max(0.0001f, duration);

//        while (t < 1f)
//        {
//            t += Time.deltaTime / duration;
//            obj.position = Vector3.Lerp(start, target, t);
//            yield return null;
//        }

//        obj.position = target;
//    }
//}





















using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Unity.VisualScripting.Metadata;

public class SwipeSwapController : MonoBehaviour
{
    public float swapDuration = 0.25f;
    public LayerMask tileLayer;

    private Camera cam;

    // Input state
    private Tile selectedTile;
    private bool isDragging = false;
    private bool isSwapping = false;

    public bool IsTapped = false;

    // Group data
    public List<Tile> currentGroupTiles = null;

    // Offset from grabbed tile (for dragging)
    private Dictionary<Tile, Vector3> groupOffsets;

    // Each tile's saved start position
    private Dictionary<Tile, Vector3> selectedStartPositions;

    // Boundary
    private Collider2D boundaryCollider;

    void Awake()
    {
        cam = Camera.main;

        GameObject boundaryObj = GameObject.FindGameObjectWithTag("Boundary");
        if (boundaryObj != null)
            boundaryCollider = boundaryObj.GetComponent<Collider2D>();
    }

    void Update()
    {
        if (Input.touchCount > 0)
        {
            IsTapped = false;
            Touch t = Input.GetTouch(0);
            HandleInput(t.position, t.phase);
        }
        else
        {
            IsTapped = true;

            if (Input.GetMouseButtonDown(0))
            {
                HandleInput(Input.mousePosition, TouchPhase.Began);
                foreach (var item in FindObjectOfType<PictureShufle>().children)
                {
                    item.GetComponent<Tile>().DetectNeighborTiles();
                }
            }
            else if (Input.GetMouseButton(0))
                HandleInput(Input.mousePosition, TouchPhase.Moved);
            else if (Input.GetMouseButtonUp(0))
                HandleInput(Input.mousePosition, TouchPhase.Ended);
        }
    }

    void HandleInput(Vector3 screenPos, TouchPhase phase)
    {
        if (isSwapping) return;

        Vector3 worldPos = cam.ScreenToWorldPoint(screenPos);
        worldPos.z = 0f;

        // ---------------- BEGIN ----------------
        if (phase == TouchPhase.Began)
        {
            RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero, 100f, tileLayer);
            if (hit.collider == null) return;

            Tile tile = hit.collider.GetComponent<Tile>();
            if (tile == null) return;

            selectedTile = tile;
            selectedTile.selectedOffset = tile.transform.position - worldPos;

            isDragging = true;

            PrepareGroupMovement(tile);

            // Bring group to front
            foreach (var t in currentGroupTiles)
            {
                SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
                if (sr != null)
                    sr.sortingOrder = 10;
            }

            // Update neighbor tiles
            tile.DetectNeighborTiles();
            foreach (var item in PictureShufle.instance.children)
                item.GetComponent<Tile>().DetectNeighborTiles();
        }

        // ---------------- DRAG ----------------
        else if (phase == TouchPhase.Moved && isDragging && selectedTile != null)
        {
            Vector3 dragPos = worldPos + selectedTile.selectedOffset;

            foreach (var t in currentGroupTiles)
                t.transform.position = dragPos + groupOffsets[t];
        }

        // ---------------- RELEASE ----------------
        else if ((phase == TouchPhase.Ended || phase == TouchPhase.Canceled) && isDragging)
        {
            isDragging = false;

            // Reset sorting order
            foreach (var t in currentGroupTiles)
            {
                SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
                if (sr != null)
                    sr.sortingOrder = 0;
            }

            // ❌ Boundary check: move back if outside
            if (!IsGroupInsideBoundary())
            {
                StartCoroutine(MoveBackIfNoSwap());
                return;
            }

            // 🔥 GROUP SWAP (BASED ON EACH TILE)
            if (TryGroupSwapOnOverlap50())
                return;

            StartCoroutine(MoveBackIfNoSwap());
        }
    }

    // -------------------------------------------------
    // GROUP PREPARATION (SAVE ALL TILE START POSITIONS)
    // -------------------------------------------------
    void PrepareGroupMovement(Tile tile)
    {
        currentGroupTiles = new List<Tile>();
        groupOffsets = new Dictionary<Tile, Vector3>();
        selectedStartPositions = new Dictionary<Tile, Vector3>();

        if (tile.groupID != -1)
        {
            foreach (var t in FindObjectsOfType<Tile>())
            {
                if (t.groupID == tile.groupID)
                {
                    currentGroupTiles.Add(t);
                    groupOffsets[t] = t.transform.position - tile.transform.position;
                    selectedStartPositions[t] = t.transform.position;
                }
            }
        }
        else
        {
            currentGroupTiles.Add(tile);
            groupOffsets[tile] = Vector3.zero;
            selectedStartPositions[tile] = tile.transform.position;
        }
    }

    // -------------------------------------------------
    // GROUP SWAP BASED ON 50% OVERLAP (PER TILE)
    // -------------------------------------------------
    bool TryGroupSwapOnOverlap50()
    {
        if (currentGroupTiles == null || currentGroupTiles.Count == 0)
            return false;

        HashSet<Tile> usedTargets = new HashSet<Tile>();
        List<(Tile groupTile, Tile target)> swaps = new List<(Tile, Tile)>();

        foreach (Tile groupTile in currentGroupTiles)
        {
            Collider2D colA = groupTile.GetComponent<Collider2D>();
            if (colA == null) continue;

            float areaA = colA.bounds.size.x * colA.bounds.size.y;

            Collider2D[] hits = Physics2D.OverlapBoxAll(
                colA.bounds.center,
                colA.bounds.size,
                0f,
                tileLayer
            );

            Tile bestTarget = null;
            float bestOverlap = 0f;

            foreach (var hit in hits)
            {
                Tile other = hit.GetComponent<Tile>();

                if (other == null ||
                    currentGroupTiles.Contains(other) ||
                    usedTargets.Contains(other))
                    continue;

                Bounds a = colA.bounds;
                Bounds b = hit.bounds;

                float overlapX = Mathf.Max(0, Mathf.Min(a.max.x, b.max.x) - Mathf.Max(a.min.x, b.min.x));
                float overlapY = Mathf.Max(0, Mathf.Min(a.max.y, b.max.y) - Mathf.Max(a.min.y, b.min.y));

                float overlapArea = overlapX * overlapY;

                if (overlapArea > bestOverlap)
                {
                    bestOverlap = overlapArea;
                    bestTarget = other;
                }
            }

            // Handle swap or move back
            if (bestTarget != null && bestOverlap >= areaA * 0.5f)
            {
                swaps.Add((groupTile, bestTarget));
                usedTargets.Add(bestTarget);
            }
            else
            {
                if (selectedStartPositions.ContainsKey(groupTile))
                    StartCoroutine(MoveTo(groupTile.transform, selectedStartPositions[groupTile], swapDuration));
            }
        }

        // Execute swaps
        foreach (var swap in swaps)
        {
            Vector3 groupSlot = selectedStartPositions[swap.groupTile];
            Vector3 targetSlot = swap.target.transform.position;

            StartCoroutine(MoveTo(swap.groupTile.transform, targetSlot, swapDuration));
            StartCoroutine(MoveTo(swap.target.transform, groupSlot, swapDuration));
        }

        return swaps.Count > 0;
    }

    // -------------------------------------------------
    // BOUNDARY CHECK
    // -------------------------------------------------
    bool IsGroupInsideBoundary()
    {
        if (boundaryCollider == null) return true;

        foreach (var tile in currentGroupTiles)
        {
            Collider2D col = tile.GetComponent<Collider2D>();
            if (col == null) continue;

            if (!boundaryCollider.bounds.Contains(col.bounds.min) ||
                !boundaryCollider.bounds.Contains(col.bounds.max))
            {
                return false;
            }
        }
        return true;
    }

    // -------------------------------------------------
    // MOVE BACK IF NO SWAP
    // -------------------------------------------------
    IEnumerator MoveBackIfNoSwap()
    {
        foreach (var t in currentGroupTiles)
            StartCoroutine(MoveTo(t.transform, selectedStartPositions[t], swapDuration));

        yield return new WaitForSeconds(swapDuration);

        currentGroupTiles = null;
        groupOffsets = null;
        selectedStartPositions = null;
    }

    // -------------------------------------------------
    // MOVE COROUTINE
    // -------------------------------------------------
    IEnumerator MoveTo(Transform obj, Vector3 target, float duration)
    {
        Vector3 start = obj.position;
        float t = 0f;

        duration = Mathf.Max(0.0001f, duration);

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            obj.position = Vector3.Lerp(start, target, t);
            yield return null;
        }
        // check neighbnours again
        //obj.transform.GetComponent<Tile>().DetectNeighborTiles();
        foreach (var item in FindObjectOfType<PictureShufle>().children)
        {
            item.GetComponent<Tile>().DetectNeighborTiles();
        }
        obj.position = target;
    }
}
