using System.Collections.Generic;
using UnityEngine;

public class Board : MonoBehaviour
{
    [SerializeField]
    private GameObject tileTemplate;

    [SerializeField]
    private Vector2Int tilesArrangement = new(4, 4);

    [SerializeField]
    private Sprite[] sprites;

    [SerializeField]
    private float spacing = 0.5F;

    private Vector2 tileSize;
    private Vector2 boardSize;

    private List<Tile> createdTiles = new();

    private Vector2 GetTileSize()
    {
        BoxCollider tileCollider = tileTemplate.GetComponent<BoxCollider>();
        return tileCollider.size;
    }

    private Vector2 GetBoardSize()
    {
        return new(
            x: tilesArrangement.x * tileSize.x + spacing * (tilesArrangement.x - 1),
            y: tilesArrangement.y * tileSize.y + spacing * (tilesArrangement.y - 1)
        );
    }

    private void CreateTile(int x, int y, int id, Sprite sprite)
    {
        Vector2 position = new(
            x: (tileSize.x + spacing) * x,
            y: (tileSize.y + spacing) * y
        );

        GameObject tileObject = Instantiate(tileTemplate, position, Quaternion.identity, transform);
        Tile tileScript = tileObject.GetComponent<Tile>();

        tileScript.SetId(id);
        tileScript.SetSprite(sprite);

        tileObject.name = $"Tile_{x}_{y}";

        createdTiles.Add(tileScript);
    }

    private int[] CreatedIdsTable()
    {
        int tilesAmount = tilesArrangement.x * tilesArrangement.y;
        int uniqueTilesAmount = tilesAmount / 2;

        int[] ids = new int[tilesAmount];

        for (int i = 1; i < tilesAmount; i++)
        {
            ids[i] = i % uniqueTilesAmount;

            int randomIndex = Random.Range(0, i + 1);

            (ids[i], ids[randomIndex]) = (ids[randomIndex], ids[i]);
        }

        return ids;
    }

    private void InitializeTiles()
    {
        int[] tileIds = CreatedIdsTable();
        int currentIdIndex = 0;

        for (int y = 0; y < tilesArrangement.y; y++)
        {
            for (int x = 0; x < tilesArrangement.x; x++)
            {
                int id = tileIds[currentIdIndex];
                Sprite sprite = sprites[id];

                CreateTile(x, y, id, sprite);

                currentIdIndex++;
            }
        }
    }

    void Awake()
    {
        tileSize = GetTileSize();
        boardSize = GetBoardSize();

        InitializeTiles();
    }

    public Vector2 GetCenter()
    {
        return (Vector2)transform.position - (tileSize / 2.0F) + (boardSize / 2.0F);
    }

    public List<Tile> GetTiles()
    {
        return createdTiles;
    }
}
