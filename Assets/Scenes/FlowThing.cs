using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlowThing : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] GameObject flowThing;


    // Update is called once per frame
    // 
    private void Update()
    {
        transform.position = flowThing.transform.position + new Vector3(0, 0, -10);
    }
}
