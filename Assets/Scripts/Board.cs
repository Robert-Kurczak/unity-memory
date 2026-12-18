using UnityEngine;

public class Board : MonoBehaviour
{
    [SerializeField]
    private GameObject tileTemplate;

    [SerializeField]
    private Vector2Int boardDimensions;

    [SerializeField]
    private float spacing = 0.5F;

    private void InitializeTiles()
    {
        BoxCollider tileCollider = tileTemplate.GetComponent<BoxCollider>();

        float tileWidth = tileCollider.size.x;
        float tileHeight = tileCollider.size.y;

        for (int y = 0; y < boardDimensions.y; y++)
        {
            for (int x = 0; x < boardDimensions.x; x++)
            {
                Vector2 offset = new(
                    x: (tileWidth + spacing) * x,
                    y: (tileHeight + spacing) * y
                );

                Instantiate(tileTemplate, offset, Quaternion.identity);
            }
        }
    }

    void Start()
    {
        InitializeTiles();
    }

    void Update()
    {

    }
}
