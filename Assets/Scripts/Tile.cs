////Tile.cs
//using System.Collections.Generic;
//using UnityEngine;

//public class Tile : MonoBehaviour
//{
//    public static Tile Instance;

//    // Position & snapping
//    public Vector3 pos;
//    public Vector3 targetPosition;
//    public Vector3 correctPosition;
//    public float threshold = 0.01f;
//    public bool fixedPos = false;

//    // Tile info
//    public int TileId;
//    public bool isFixed;
//    public bool movedByUser = false;

//    // Drag offset
//    public Vector3 selectedOffset;

//    // Movement tracking
//    private Vector3 lastFramePosition;

//    // Neighbor rules
//    public List<TileNeighborData> validNeighbors = new List<TileNeighborData>();

//    // Tiles matched by rules
//    public List<Tile> MatchedSprites = new List<Tile>();

//    // Group ID (-1 = not grouped)
//    public int groupID = -1;

//    private void Awake()
//    {
//        Instance = this;
//        lastFramePosition = transform.position;
//    }

//    private void Start()
//    {
//        DetectNeighborTiles();
//    }

//    private void Update()
//    {
//        // Check snapping distance
//        fixedPos = Vector3.Distance(transform.position, targetPosition) < threshold;

//        // Tracking movement internally (not logging here)
//        if (movedByUser && transform.position != lastFramePosition)
//        {
//            // delta available if needed
//        }

//        lastFramePosition = transform.position;
//    }

//    // --------------------------------------------------------------
//    // MAIN NEIGHBOR DETECTION + GROUP MANAGEMENT
//    // --------------------------------------------------------------
//    public void DetectNeighborTiles()
//    {
//        SpriteRayChecker checker = GetComponent<SpriteRayChecker>();

//        if (checker == null)
//        {
//            Debug.LogError("SpriteRayChecker NOT found on tile: " + name);
//            return;
//        }

//        BoxCollider2D col = GetComponent<BoxCollider2D>();
//        if (col == null)
//        {
//            Debug.LogError("BoxCollider2D missing on tile: " + name);
//            return;
//        }

//        Vector2[] directions = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
//        string[] sideNames = { "UP", "DOWN", "LEFT", "RIGHT" };

//        float halfX = col.size.x * 0.55f;
//        float halfY = col.size.y * 0.55f;

//        MatchedSprites.Clear();
//        groupID = -1;

//        for (int i = 0; i < directions.Length; i++)
//        {
//            Vector2 dir = directions[i];
//            string side = sideNames[i];

//            Vector2 offset = Vector2.zero;

//            if (dir == Vector2.up) offset = new Vector2(0, halfY);
//            if (dir == Vector2.down) offset = new Vector2(0, -halfY);
//            if (dir == Vector2.left) offset = new Vector2(-halfX, 0);
//            if (dir == Vector2.right) offset = new Vector2(halfX, 0);

//            Vector2 origin = (Vector2)transform.position + offset;

//            RaycastHit2D hit = Physics2D.Raycast(origin, dir, checker.rayDistance, checker.spriteLayer);

//            if (hit.collider != null)
//            {
//                Tile t = hit.collider.GetComponent<Tile>();

//                if (t != null && t != this)
//                {
//                    TileNeighborData match =
//                        validNeighbors.Find(v => v.tileId == t.TileId && v.customValue == side);

//                    if (match != null)
//                    {
//                        MatchedSprites.Add(t);

//                        // GROUPING
//                        if (groupID == -1 && t.groupID == -1)
//                        {
//                            int newGroup = GetInstanceID();
//                            groupID = newGroup;
//                            t.groupID = newGroup;
//                        }
//                        else if (groupID != -1 && t.groupID == -1)
//                        {
//                            t.groupID = groupID;
//                        }
//                        else if (groupID == -1 && t.groupID != -1)
//                        {
//                            groupID = t.groupID;
//                        }
//                    }
//                }
//            }

//            Debug.DrawRay(origin, dir * checker.rayDistance, Color.green, 0.3f);
//        }

//        if (MatchedSprites.Count == 0)
//            groupID = -1;
//    }
//}



















using System.Collections.Generic;
using UnityEngine;

public class Tile : MonoBehaviour
{
    public static Tile Instance;

    // Position & snapping
    public Vector3 pos;
    public Vector3 targetPosition;
    public Vector3 correctPosition;
    public float threshold = 0.01f;
    public bool fixedPos = false;

    // Tile info
    public int TileId;
    public bool isFixed;
    public bool movedByUser = false;

    // Drag offset
    public Vector3 selectedOffset;

    // Movement tracking
    private Vector3 lastFramePosition;

    // Valid neighbors (rules)
    public List<TileNeighborData> validNeighbors = new List<TileNeighborData>();

    // Tiles matched by rules
    public List<Tile> MatchedSprites = new List<Tile>();

    // Group ID
    public int groupID = -1;

    void Awake()
    {
        Instance = this;
        lastFramePosition = transform.position;
    }

    void Start()
    {
        DetectNeighborTiles();
    }

    void Update()
    {
        fixedPos = Vector3.Distance(transform.position, targetPosition) < threshold;

        if (movedByUser && transform.position != lastFramePosition)
        {
            // movement tracking optional
        }

        lastFramePosition = transform.position;
    }

    // --------------------------------------------------------------
    // MAIN NEIGHBOR DETECTION (4 directions)
    // --------------------------------------------------------------
    public void DetectNeighborTiles()
    {
        SpriteRayChecker checker = GetComponent<SpriteRayChecker>();

        if (checker == null)
        {
            Debug.LogError("SpriteRayChecker NOT found on tile: " + name);
            return;
        }

        BoxCollider2D col = GetComponent<BoxCollider2D>();

        if (col == null)
        {
            Debug.LogError("BoxCollider2D missing on tile: " + name);
            return;
        }

        Vector2[] directions = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        string[] sideNames = { "UP", "DOWN", "LEFT", "RIGHT" };

        float halfX = col.size.x * 0.55f;
        float halfY = col.size.y * 0.55f;

        MatchedSprites.Clear();

        for (int i = 0; i < directions.Length; i++)
        {
            Vector2 dir = directions[i];
            string side = sideNames[i];

            Vector2 offset = Vector2.zero;

            if (dir == Vector2.up) offset = new Vector2(0, halfY);
            if (dir == Vector2.down) offset = new Vector2(0, -halfY);
            if (dir == Vector2.left) offset = new Vector2(-halfX, 0);
            if (dir == Vector2.right) offset = new Vector2(halfX, 0);

            Vector2 origin = (Vector2)transform.position + offset;

            RaycastHit2D hit = Physics2D.Raycast(origin, dir, checker.rayDistance, checker.spriteLayer);

            if (hit.collider != null)
            {
                Tile t = hit.collider.GetComponent<Tile>();

                if (t != null && t != this)
                {
                    // Validate neighbor using rules
                    TileNeighborData match =
                        validNeighbors.Find(v => v.tileId == t.TileId && v.customValue == side);

                    if (match != null)
                        MatchedSprites.Add(t);
                }
            }

            Debug.DrawRay(origin, dir * checker.rayDistance, Color.green, 0.3f);
        }

        // After detecting neighbors → recursively build the entire group
        BuildFullGroup();
    }

    // --------------------------------------------------------------
    // GROUPING USING BFS (REAL FIX) — MAKES ONE BIG GROUP
    // --------------------------------------------------------------
    void BuildFullGroup()
    {
        // Reset group
        groupID = -1;

        // If no neighbors, no group
        if (MatchedSprites.Count == 0)
            return;

        // BFS queue
        Queue<Tile> queue = new Queue<Tile>();
        HashSet<Tile> visited = new HashSet<Tile>();

        // Start BFS from this tile
        queue.Enqueue(this);
        visited.Add(this);

        // Unique group ID for all connected tiles
        int newGroupID = GetInstanceID();

        while (queue.Count > 0)
        {
            Tile tile = queue.Dequeue();
            tile.groupID = newGroupID;

            // Make sure each tile has correct neighbor data refreshed
            foreach (Tile neighbor in tile.MatchedSprites)
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    queue.Enqueue(neighbor);
                }
            }
        }
    }
}
