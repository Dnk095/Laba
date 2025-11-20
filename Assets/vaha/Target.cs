using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] private Rigidbody _swither;

    private float _speed = 1.0f;
   
    private void FixedUpdate()
    {
       
        Move();
    }

    private void OnEnable()
    {
       _swither.isKinematic = true;
    }
    private void Move()
    {
        transform.Translate(0, 0, 1 * Time.fixedDeltaTime * _speed) ;
    }
   
    public void Return()
    {
       gameObject.SetActive(false);
    }
}
