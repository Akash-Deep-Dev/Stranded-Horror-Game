using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{   
    public  Transform target;
    private NavMeshAgent agent;
    public Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        bool moving = agent.velocity.magnitude>0.1f;

        anim.SetBool("isWalking",moving);

        if(target != null)
        {
            agent.SetDestination(target.position);
        }
    }
}
