using System.Net.NetworkInformation;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class humanoidAIMovementRaycast : MonoBehaviour
{
    //public variables
    public Transform target;
    public bool isAggro;
    //public bool blocked;
    

    //private variables
    private NavMeshAgent agent;
    private bool ghostRaycast;
    [SerializeField] private float lookRadius = 10f;
    [SerializeField] private float maxRayDistance = 10f;
    //private NavMeshHit hitInfo;
    private GameObject playerTag;
    private GameObject ghostTag;
    private GameObject enviromentTag;
    //[SerializeField] private float ghostRadius = 50f;
    //[SerializeField] private float avoidantForce = 20f;

    void Start()
    {
        isAggro = false;
        target = playerManager.instance.player.transform;
        agent = GetComponent<NavMeshAgent>();
        playerTag = GameObject.FindWithTag("Player");
        ghostTag = GameObject.FindWithTag("Ghost");
        enviromentTag = GameObject.FindWithTag("Enviroment");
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
                enemyRaycast();
            }   
    }

    void faceTarget() //fuction to make ghost face player
    {
        Vector3 direction = (target.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
    }

    void enemyRaycast() //fix raycast logic
    {
        //blocked = NavMesh.Raycast(transform.position, target.position, out hitInfo, NavMesh.AllAreas); // make regular raycast instead of navmesh raycast
        //Debug.DrawLine(transform.position, target.position, ghostRaycast ? Color.red : Color.blue);
        ghostRaycast = Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), maxRayDistance);

        if (ghostRaycast)
        {
            Debug.DrawRay(transform.position, Vector3.up, Color.red);
            isAggro = false; 
            agrro();
        }                
        else
        {
            Debug.DrawRay(transform.position, Vector3.up, Color.blue);
            isAggro = true;
            agrro();   
        }             
    }

    void agrro()
    {
        if(isAggro)
        {
            faceTarget(); //ghost turns to player
            agent.SetDestination(target.position); //nav mesh destination set to target object
        }
        else
        {
            //deagrro, stop following player
        }
    }
}
