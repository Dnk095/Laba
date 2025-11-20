using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    private const string Horizontal = "Horizontal";
    private const string Vertical = "Vertical";

    public float VerticalDirection { get; private set; }
    public float HorizontalDirection { get; private set; }
    public Vector2 MouseRotate { get; private set; }

    public event Action Jumping;
    public event Action Shoting;

    private void Update()
    {
        HorizontalDirection = Input.GetAxis(Horizontal);
        VerticalDirection = Input.GetAxis(Vertical);
        MouseRotate = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));

        if (Input.GetKeyDown(KeyCode.Space))
            Jumping?.Invoke();

        if (Input.GetMouseButtonDown(0))
            Shoting?.Invoke();
    }
}
