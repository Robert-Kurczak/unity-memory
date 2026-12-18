using UnityEngine;

public class Camera : MonoBehaviour
{
    [SerializeField]
    private Board board;

    [SerializeField]
    private float boardDistance;

    private void PositionCamera()
    {
        Vector2 boardCenter = board.GetCenter();

        transform.position = new(
            x: boardCenter.x,
            y: boardCenter.y,
            z: boardDistance
        );
    }

    void Start()
    {
        PositionCamera();
    }

    void Update()
    {

    }
}
