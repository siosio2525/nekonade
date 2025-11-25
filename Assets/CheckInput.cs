using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckInput : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonUp(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if(Physics.Raycast(ray, out hit,100))
            {
                if(null != hit.collider.gameObject)
                {
                    print("ìñÇΩÇËîªíËî≠ê∂ÅIÅI"+ hit.collider.gameObject.name);
                }
            }
        }

    }
}
