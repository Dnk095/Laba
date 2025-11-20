using UnityEngine;
using System.Collections;
using System.Runtime.CompilerServices;

public class MonumetnSpawner : MonoBehaviour
{
    [SerializeField] private MonumentPool _monumentPool;
    [SerializeField] private Transform _startPos;

    private Monument _monument;
   
    private void Start()
    {
        StartCoroutine(SpawnMonument());
    }
   
    private IEnumerator SpawnMonument()
    {
        while(true)
        {
            _monument= _monumentPool.GetObject();
            _monument.transform.position=_startPos.position;
            _monumentPool._counter++;
            
            yield return new WaitForSeconds(2f);
        }
        
    }
}
