using UnityEngine;

public class LockOn : MonoBehaviour {
    public GameObject target;
    public float offsetX;
    public float offsetY;
    public float offsetZ;
    public float angleX;
    public float angleY;
    public float angleZ;
    public bool isLocked = true;

    // Update is called once per frame
    void Update()
    {
        if (isLocked)
        {
            transform.position = target.transform.position + new Vector3(offsetX, offsetY, offsetZ);
            transform.eulerAngles = new Vector3(angleX, angleY, angleZ);
        }
    }
}
