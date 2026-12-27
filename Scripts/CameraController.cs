using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{  // public Transform player;
    // public Transform PlayerPrefab;
    // private float Y=1.5f;
    // public Transform target; // 玩家角色的 Transform
    // public float smoothSpeed = 0.125f;
    // public Vector3 offset;
    public Transform target; // 玩家角色的 Transform
    public float smoothSpeed = 0.125f;
    public Vector3 offset;

    // Start is called before the first frame update
   

    // Update is called once per frame
    // void LateUpdate()
    // {
    // transform.position= new Vector3(player.position.x,player.position.y+Y,-10f);
    // //transform.position= new Vector3(PlayerPrefab.position.x,PlayerPrefab.position.y,0);
        
    // }
    void LateUpdate()
    {
        if (target != null)
        {
            Vector3 desiredPosition = target.position + offset;
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
            transform.position = new Vector3(smoothedPosition.x, smoothedPosition.y, -10f);
        }
    }
}









