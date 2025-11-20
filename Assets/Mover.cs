using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private float _speed;

    private Vector2 _currentPosition;

    private void Start()
    {
        _currentPosition = Input.mousePosition;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        if (_inputReader.VerticalDirection != 0)
            Move(0, 0, _inputReader.VerticalDirection);

        if (_inputReader.HorizontalDirection != 0)
            Move(_inputReader.HorizontalDirection, 0, 0);
    }

    private void Move(float x, float y, float z)
    {
        Vector3 direction = new(x, y, z);

        transform.Translate(_speed * direction * Time.fixedDeltaTime);
    }
}
