using UnityEngine;

public class ExitZone : MonoBehaviour
{
    // 1. If "Is Trigger" is CHECKED, this runs:
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("TRIGGER EVENT: Something entered! Object Name: " + other.name + " | Tag: " + other.tag);

        if (other.CompareTag("Player"))
        {
            Debug.Log(">>> PLAYER DETECTED! WINNING! <<<");
            WinGame();
        }
    }

    // 2. If "Is Trigger" is UNCHECKED (accidentally), this runs:
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("COLLISION EVENT: Something hit me! Name: " + collision.gameObject.name);

        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log(">>> PLAYER COLLISION DETECTED! WINNING! <<<");
            WinGame();
        }
    }

    void WinGame()
    {
        if (DirectorScript.Instance != null)
        {
            DirectorScript.Instance.PlayerWon();
        }
        else
        {
            Debug.LogError("CRITICAL ERROR: DirectorScript is missing from the Scene!");
        }
    }
}