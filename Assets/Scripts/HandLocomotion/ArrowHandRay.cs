using System.Collections;
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(LineRenderer))]
public class ArrowHandRay : MonoBehaviour
{

    [Header("Settings")]

    public GameObject teleportLocationFeedback;

    public GameObject playerObject;

    [Tooltip("Max distance of the ray.")]
    public float rayCastDistance;

    [Tooltip("Offset of the ray starting point.")]
    public Vector3 originOffset;

    [Tooltip("Ray material. This is the displayed(rendered) material")]
    public Material rayMaterial;

    [Tooltip("Ray witdh. This is the tickness of the displayed ray.")]
    public float rayWidthStart =  1.5f;
    public float rayWidthEnd = 1f;

    public bool isAiming =  false;
    public bool aimHitGround = false;

    public LayerMask IgnoreLayer;

    private Vector3 destination;
    private LineRenderer lineRender;

    private bool hasTeleported = false;

    void Start()
    {

        if (rayMaterial == null)
        {
            rayMaterial = GetComponent<MeshRenderer>().material;
        }

        lineRender = GetComponent<LineRenderer>();
        lineRender.material = rayMaterial;
        lineRender.startWidth = rayWidthStart;
        lineRender.endWidth = rayWidthEnd;

        
    }
    

    public void SwitchAiming()
    {
        isAiming = !isAiming;
    }
   
    private void CheckDestination()
    {
        Ray ray = new Ray(transform.position, -(transform.rotation * Vector3.forward));

        Debug.DrawRay(ray.origin,ray.direction*rayCastDistance,Color.red);


        RaycastHit[] hit;

        hit = Physics.RaycastAll(ray.origin,ray.direction, rayCastDistance,~IgnoreLayer);
       
        if (hit.Length != 0) {
            //Array.Sort(hit, delegate (RaycastHit hit1, RaycastHit hit2) { return hit1.distance.CompareTo(hit2.distance); });
            if (hit[0].collider.tag == "Floor")
            {
                //Teleporting Area
                destination = hit[0].point;
                //set teleport ghost
                teleportLocationFeedback.SetActive(true);
                teleportLocationFeedback.transform.position = new Vector3(destination.x,teleportLocationFeedback.transform.position.y,destination.z);

                Vector3 rayFakeOffset = MultiplieVectors(ray.origin, originOffset);

                lineRender.enabled = true;
                lineRender.SetPosition(0, rayFakeOffset);
                lineRender.SetPosition(1, teleportLocationFeedback.transform.position);

                aimHitGround = true;
                Debug.Log("Hit Location: " + destination);

            }
            else
            {
                //not show teleport
                aimHitGround = false;
                lineRender.enabled = false;
                teleportLocationFeedback.SetActive(false);
            }

            Array.Clear(hit, 0, hit.Length);

        }
        else
        {
            aimHitGround = false;
            lineRender.enabled = false;
            teleportLocationFeedback.SetActive(false);

        }
       
    }

    private Vector3 MultiplieVectors(Vector3 a, Vector3 b)
    {
        return new Vector3(a.x * b.x, a.y * b.y, a.z * b.z);
    }
    void Update()
    {
        if(isAiming == true)
        {
            CheckDestination();
        }
        else
        {
            teleportLocationFeedback.SetActive(false);
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("aaaaaaaaa");
        if(other.gameObject.tag == "LeftHandTrigger" && hasTeleported == false)
        {
            Debug.Log("collided");
            playerObject.transform.position = new Vector3(destination.x, playerObject.transform.position.y, destination.z);
            for(int i=0;i < playerObject.transform.childCount; i++)
            {
                playerObject.transform.GetChild(i).transform.position = new Vector3(playerObject.transform.position.x, playerObject.transform.position.y, playerObject.transform.position.z);
            }
            hasTeleported = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if(isAiming == true)
            hasTeleported = false;   
    }
}
