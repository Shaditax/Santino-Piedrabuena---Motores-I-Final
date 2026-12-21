using System.Collections;
using TMPro;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class HealthSystem : MonoBehaviour
{
    public bool isPlayer = false;
    public PlayerController playerController;
    public Animator animatorController;
    public NavMeshAgent agent;
    public CapsuleCollider hitbox;

    private void Start()
    {
        playerController = FindFirstObjectByType<PlayerController>();
        animatorController = GetComponentInChildren<Animator>();
        agent = GetComponent<NavMeshAgent>();
        hitbox = GetComponent<CapsuleCollider>();
    }

    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isPlayer)
        {
            if (collision.gameObject.CompareTag("Enemy"))
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.GameOver();
                }
            }

            if (collision.gameObject.GetComponent<Projectile>())
            {
                GameManager.Instance.GameOver();
            }
        }

        if (collision.gameObject.GetComponent<Projectile>())
        {
            StartCoroutine(Muelto());
        }

    }

    public IEnumerator Muelto()
    {
        animatorController.SetBool("Muelto", true);
        playerController.ActualizarPuntos(10);
        agent.speed = 0;
        hitbox.enabled = false;
        yield return new WaitForSeconds(3);
        Destroy(gameObject);
    }
}