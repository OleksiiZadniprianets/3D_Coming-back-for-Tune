using System.Collections.Generic;
using UnityEngine;

public class RoadManager : MonoBehaviour
{
    public GameObject tilePrefab;
    public int tilesCount = 5;
    public float tileLength = 10f;

    private List<GameObject> tiles = new List<GameObject>();
    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;

        for (int i = 0; i < tilesCount; i++)
        {
            SpawnTile(i * tileLength);
        }
    }

    void Update()
    {
        if (player.position.z > tiles[0].transform.position.z + tileLength)
        {
            MoveTileForward();
        }
    }

    void SpawnTile(float zPos)
    {
        GameObject tile = Instantiate(tilePrefab, new Vector3(0, 0, zPos), Quaternion.identity);
        tiles.Add(tile);
    }

    void MoveTileForward()
    {
        GameObject firstTile = tiles[0];
        tiles.RemoveAt(0);

        float newZ = tiles[tiles.Count - 1].transform.position.z + tileLength;

        firstTile.transform.position = new Vector3(0, 0, newZ);

        tiles.Add(firstTile);
    }
}