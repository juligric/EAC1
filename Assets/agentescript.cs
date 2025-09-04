using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class agentescript : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] NavMeshAgent agent;
    [SerializeField] Animator anim;
    [SerializeField] Transform targetTR;
    [SerializeField] Transform target2TR;
    [SerializeField] bool yendo;
    [SerializeField] bool isMinion;
    void awake ()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!agent.pathPending && agent.remainingDistance< 0.2)
        {
            agent.destination = targetTR.position;
            yendo = false;
        }
        else
        {
            agent.destination = target2TR.position;
            yendo = true;
        }
        agent.destination = targetTR.position; 
        anim.SetFloat("speed", agent.velocity.magnitude);
    }
}
