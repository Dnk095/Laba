using UnityEngine;

public class Yeas : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private float _rotateSpeed;

    private Transform _parent;

    private float y = 0;

    private Vector2 _currentPosition;
    
    private void Awake()
    {
        _parent = GetComponentInParent<BoxCollider>().transform;
    }

    private void Start()
    {
        _currentPosition = Input.mousePosition;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        Rotate();
    }

    private void Rotate()
    {
        Vector3 rotate = new(0, _inputReader.MouseRotate.x, _parent.rotation.z);
        Vector3 rotateY = new(_inputReader.MouseRotate.y, 0, 0);

        _parent.Rotate(rotate * _rotateSpeed * Time.fixedDeltaTime);


        y += rotateY.x;
        y = Mathf.Clamp(y, -40, 40);
        transform.localRotation = Quaternion.Euler(y, 0, 0);
    }
}
