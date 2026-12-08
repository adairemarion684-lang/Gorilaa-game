using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class MonsterChaseAI : MonoBehaviour
{
    public float detectionRange = 22f;
    public float giveUpRange = 30f;
    public float repathInterval = 0.2f;
    NavMeshAgent agent;
    Transform target;
    float nextRepath;

    void Awake() { agent = GetComponent<NavMeshAgent>(); }

    void Update()
    {
        if (!target) FindNearestPlayer();
        if (!target)
        {
            if (agent.hasPath) agent.ResetPath();
            return;
        }

        float distance = Vector3.Distance(transform.position, target.position);
        if (distance > giveUpRange)
        {
            target = null;
            agent.ResetPath();
            return;
        }

        if (distance <= detectionRange && Time.time >= nextRepath)
        {
            agent.SetDestination(target.position);
            nextRepath = Time.time + repathInterval;
        }
    }

    void FindNearestPlayer()
    {
        float best = detectionRange;
        foreach (GameObject player in GameObject.FindGameObjectsWithTag("Player"))
        {
            float d = Vector3.Distance(transform.position, player.transform.position);
            if (d < best) { best = d; target = player.transform; }
        }
    }
}
