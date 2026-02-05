using System.Collections;
using UnityEngine;

public class Hazard : MonoBehaviour
{
    private GameObject player;
    private LockOn cameraLock;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        cameraLock = Camera.main.GetComponent<LockOn>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player && !player.GetComponent<Controller>().isDead)
        {
            player.GetComponent<Controller>().isDead = true;
            cameraLock.isLocked = false;
            StartCoroutine(ResetPlayer());
        }
    }

    IEnumerator ResetPlayer()
    {
        yield return new WaitForSeconds(2);

        player.GetComponent<Controller>().isDead = false;
        player.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        player.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
        player.transform.position = player.GetComponent<Controller>().activeRespawn.position;
        cameraLock.isLocked = true;
    }
}
