using UnityEngine;

public class SetActiveRespawnTrigger : MonoBehaviour
{
    private GameObject player;
    public Transform newRespawn;

    void Start()
    {
        player = GameObject.Find("Player");
    }

    void OnTriggerEnter(Collider other)
    {
        if (!player.GetComponent<Controller>().hardmode && other.gameObject == player && !player.GetComponent<Controller>().isDead)
        {
            player.GetComponent<Controller>().activeRespawn = newRespawn;
        }
    }
}
