using System.Collections.Generic;
using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager instance;

    public List<GameObject> sortedSprites = new List<GameObject>();
    public List<GameObject> UnsortedSprites = new List<GameObject>();

    public PictureShufle pictureShuffle;
    public List<GameObject> connectedTiles;
    // Track last known positions for sorted tiles
    private Dictionary<GameObject, Vector3> lastPositions = new Dictionary<GameObject, Vector3>();

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        CategorizeTiles();
        SaveInitialPositions();
    }

    void Update()
    {
        CategorizeTiles();   // (You can remove this from Update if not needed)

    }


    // Save all sorted sprite positions once
    void SaveInitialPositions()
    {
        lastPositions.Clear();

        foreach (var tile in sortedSprites)
        {
            lastPositions[tile] = tile.transform.position;
        }
    }


    public void CategorizeTiles()
    {
        sortedSprites.Clear();
        UnsortedSprites.Clear();

        if (pictureShuffle == null) return;

        foreach (GameObject child in pictureShuffle.children)
        {
            Tile tile = child.GetComponent<Tile>();
            if (tile == null) continue;

            if (tile.fixedPos)
            {
                if (!sortedSprites.Contains(child))
                    sortedSprites.Add(child);

                if (!lastPositions.ContainsKey(child))
                    lastPositions.Add(child, child.transform.position);
            }
            else
            {
                if (!UnsortedSprites.Contains(child))
                    UnsortedSprites.Add(child);
            }
        }
    }


   
}


