using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class SkeletonAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;

    [Header("Audio")]
    public AudioClip guardKillSound;   // Drag 'GuardKillPlayer' here
    public AudioClip playerDeathSound; // Drag 'PlayerDeath' here
    private AudioSource audioSource;   // Automatically gets the component

    [Header("Settings")]
    public float attackRange = 1.5f;
    public float attackDelay = 1.2f; // Increased slightly to let audio play out

    private NavMeshAgent agent;
    private Animator animator;
    private bool isDead = false;
    private bool hasAttacked = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>(); // Get speaker

        // Add an AudioSource if one doesn't exist
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (player == null)
        {
            GameObject foundPlayer = GameObject.FindGameObjectWithTag("Player");
            if (foundPlayer != null) player = foundPlayer.transform;
        }
    }

    void Update()
    {
        if (Time.timeScale == 0) return;
        if (isDead || player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            if (!hasAttacked)
            {
                hasAttacked = true;
                agent.isStopped = true;

                // 1. Play Animation
                if (animator != null) animator.SetBool("IsAttacking", true);

                // 2. Play the GUARD ATTACK sound immediately
                if (audioSource != null && guardKillSound != null)
                    audioSource.PlayOneShot(guardKillSound);

                // 3. Start the sequence
                StartCoroutine(KillPlayerSequence());
            }
        }
        else
        {
            if (!hasAttacked)
            {
                agent.isStopped = false;
                agent.SetDestination(player.position);
                if (animator != null) animator.SetBool("IsAttacking", false);
            }
        }
    }

    IEnumerator KillPlayerSequence()
    {
        // STEP 1: Wait for half the animation (0.6 seconds if delay is 1.2)
        yield return new WaitForSeconds(attackDelay / 2f);

        // STEP 2: Play PLAYER DEATH sound (in the middle of the attack)
        if (audioSource != null && playerDeathSound != null)
            audioSource.PlayOneShot(playerDeathSound);

        // STEP 3: Wait the rest of the time
        yield return new WaitForSeconds(attackDelay / 2f);

        // STEP 4: Game Over
        DirectorScript.Instance.PlayerDied();
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        agent.enabled = false;
        GetComponent<Collider>().enabled = false;
        StopAllCoroutines();

        if (animator != null) animator.SetTrigger("Die");
        Destroy(gameObject, 5f);
    }
}