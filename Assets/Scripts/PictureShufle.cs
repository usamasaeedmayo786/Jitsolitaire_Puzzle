using System.Collections.Generic;
using UnityEngine;
using static Unity.VisualScripting.Metadata;

public class PictureShufle : MonoBehaviour
{
    public static PictureShufle instance;
    private List<Transform> pieces = new List<Transform>();
    private List<Vector3> positions = new List<Vector3>();

    public List<GameObject> children = new List<GameObject>();
  
    public PuzzleManager puzzleManager;

private void Awake()
    {
        instance = this;
        AddAllChildrenToList(this.transform);

        foreach (Transform child in transform)
        {
            pieces.Add(child);
            positions.Add(child.position);
        }

        // Shuffle positions list
        ShuffleList(positions);

        // Apply shuffled positions to children
        for (int i = 0; i < pieces.Count; i++)
        {
            pieces[i].position = positions[i];
        }
    }
    void Start()
    {
        PuzzleManager.instance.CategorizeTiles();
        //foreach (var item in children)
        //{
        //    item.GetComponent<Tile>().DetectNeighborTiles();
        //}
    }
    public void AddAllChildrenToList(Transform parent)
    {
        children.Clear(); // optional (removes old entries)

        foreach (Transform child in parent)
        {
            children.Add(child.gameObject);
        }
        //foreach (var item in children)
        //{
        //    item.GetComponent<Tile>().DetectNeighborTiles();
        //}
    }

    // Fisher–Yates Shuffle
    void ShuffleList(List<Vector3> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            Vector3 temp = list[i];
            int randomIndex = Random.Range(i, list.Count);

            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
       
    }
}
