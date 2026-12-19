using UnityEngine;

public class Tile : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer renderer;

    [SerializeField]
    private Animator animator;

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

    public void Show()
    {
        animator.SetBool("IsFlipped", true);
    }

    public void Hide()
    {
        animator.SetBool("IsFlipped", false);
    }
}
