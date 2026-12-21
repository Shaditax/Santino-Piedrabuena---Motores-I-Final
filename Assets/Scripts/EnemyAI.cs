using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] private float refreshInterval = 0.25f;
    [SerializeField] private float sightRange = 12f;

    private NavMeshAgent agent;
    private Transform player;
    private float timer;
    private bool alerted;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GameObject target = GameObject.FindGameObjectWithTag("Player");
        if (target != null)
            player = target.transform;
    }

    private void Update()
    {
        if (player == null || !agent.isOnNavMesh) return;

        if (!alerted && Vector3.Distance(transform.position, player.position) <= sightRange)
            alerted = true;

        if (!alerted) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = refreshInterval;

        agent.SetDestination(player.position);
    }
}