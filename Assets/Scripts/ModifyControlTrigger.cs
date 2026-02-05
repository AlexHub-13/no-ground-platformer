using UnityEngine;

public class ModifyControlTrigger : MonoBehaviour
{
    private Controller controller;
    public bool allowX = true;
    public bool allowZ = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GameObject.Find("Player").GetComponent<Controller>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == GameObject.Find("Player"))
        {
            controller.allowX = allowX;
            controller.allowZ = allowZ;
        }
    }
}
