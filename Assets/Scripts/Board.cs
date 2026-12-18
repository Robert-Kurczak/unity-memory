using UnityEngine;

public class Board : MonoBehaviour
{
    [SerializeField]
    private GameObject tileTemplate;

    [SerializeField]
    private Vector2Int tilesArrangement = new(4, 4);

    [SerializeField]
    private float spacing = 0.5F;

    private Vector2 tileSize;
    private Vector2 boardSize;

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

    private void InitializeTiles()
    {
        for (int y = 0; y < tilesArrangement.y; y++)
        {
            for (int x = 0; x < tilesArrangement.x; x++)
            {
                Vector2 position = new(
                    x: (tileSize.x + spacing) * x,
                    y: (tileSize.y + spacing) * y
                );

                GameObject tile = Instantiate(tileTemplate, position, Quaternion.identity, transform);
                tile.name = $"Tile_{x}_{y}";
            }
        }
    }

    void Awake()
    {
        tileSize = GetTileSize();
        boardSize = GetBoardSize();
    }

    void Start()
    {
        InitializeTiles();
    }

    void Update()
    {

    }

    public Vector2 GetCenter()
    {
        return (Vector2)transform.position - (tileSize / 2.0F) + (boardSize / 2.0F);
    }
}
