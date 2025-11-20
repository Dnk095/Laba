using System;
using Unity.VisualScripting;
using UnityEngine;

public class PoolTrigger : MonoBehaviour
{
    [SerializeField] private MonumentPool _monumentPool;  

    private void Awake()
    {
        transform.position = new Vector3(-4.8f, 1f, 4.7f);        
    }
  
    private void OnTriggerEnter (Collider other)
    {
        if(other.gameObject.tag == "One")
        {
            _monumentPool.RerunToPool();
            
        }              
    }
}
