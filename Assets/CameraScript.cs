using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public Transform actor;
    Transform trans;
    
    void Start()
    {
        trans = GetComponent<Transform>();
    }

    
    void Update()
    {
        trans.position = new Vector3(actor.position.x+3, 0.59f, -10);
    }
}

