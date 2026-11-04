using System.Net.NetworkInformation;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class humanoidAIMovementRaycastVersion2 : MonoBehaviour
{
    //tutorial used
    //https://youtu.be/xppompv1DBg?si=Fwt6G4p4G2xZdC3k
    //attached to humanoid game object
    //public variables
    public Transform target;
    public bool isAggro;
    

    //private variables
    private NavMeshAgent agent;
    //private bool ghostRaycast;
    [SerializeField] private float lookRadius = 30f;
    [SerializeField] private float aggroRadius = 10f;
    //[SerializeField] private float maxRayDistance = 30f;


    //[SerializeField] private float ghostRadius = 50f;
    //[SerializeField] private float avoidantForce = 20f;

    void Start()
    {
        isAggro = false;
        target = playerManager.instance.player.transform;
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
    }

    void FixedUpdate() //fixed update for collisions
    {
        navmeshDetectionRadius();        
    }


    void navmeshDetectionRadius() //detects if player has entered agents radius  
    {
        float distance = Vector3.Distance(target.position, transform.position);
        if (distance <= lookRadius)
        {
            faceTarget();
            agrro();
        }

        if (distance <= aggroRadius)
        {
            isAggro = true;
        }
        else if (distance > aggroRadius)
        {
            isAggro = false;
        }
    }

    void faceTarget() //fuction to make ghost face player
    {
        Vector3 direction = (target.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
    }

    //void enemyRaycast() //fix raycast logic
    //{
        //ghostRaycast = Physics.Raycast(transform.position,transform.TransformDirection(Vector3.forward), out RaycastHit hit, maxRayDistance);
        //if(ghostRaycast)
        //{
           // Debug.DrawRay(transform.position,transform.TransformDirection(Vector3.forward), Color.red);
        //}
        //else if (!ghostRaycast)
        //{
            //Debug.DrawRay(transform.position,transform.TransformDirection(Vector3.forward), Color.blue);
        //}
    //}

    void agrro()
    {
        if(isAggro)
        {
            agent.SetDestination(target.position); //nav mesh destination set to target object
        }
        else
        {
            //deagrro, stop following player
        }
    }
}
