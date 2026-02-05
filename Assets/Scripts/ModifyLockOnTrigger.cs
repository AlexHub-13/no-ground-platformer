using UnityEngine;

public class ModifyLockOnTrigger : MonoBehaviour
{
    public float offsetX;
    public float offsetY;
    public float offsetZ;
    public float angleX;
    public float angleY;
    public float angleZ;
    private LockOn lockOn;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lockOn = Camera.main.GetComponent<LockOn>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == lockOn.target)
        {
            lockOn.offsetX = offsetX;
            lockOn.offsetY = offsetY;
            lockOn.offsetZ = offsetZ;
            lockOn.angleX = angleX;
            lockOn.angleY = angleY;
            lockOn.angleZ = angleZ;
        }
    }
}
