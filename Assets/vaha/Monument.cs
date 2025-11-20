using UnityEngine;

public class Monument : MonoBehaviour
{
    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        transform.Translate(Vector3.forward * Time.fixedDeltaTime);
    }


}



