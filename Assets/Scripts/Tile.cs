using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Tile : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer renderer;

    [SerializeField]
    private Animator animator;

    private int id;

    private void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject())
            return;

        OnClicked?.Invoke(this);
    }

    public event Action<Tile> OnClicked;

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
        animator.SetTrigger("Show");
    }

    public void Hide()
    {
        animator.SetTrigger("Hide");
    }
}
