using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camera : MonoBehaviour
{
    public Transform PlayerPos;

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(PlayerPos.position.x , PlayerPos.position.y, transform.position.z);
    }
}
