using UnityEngine;

public class Tile : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer renderer;

    private int id;

    public int GetId()
    {
        return id;
    }

    public void SetId(int value)
    {
        id = value;
    }

    public void SetSprite(Sprite sprite)
    {
        renderer.sprite = sprite;
    }
}
