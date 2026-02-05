using System.Collections.Generic;
using UnityEngine;

public class AbilityHandling : MonoBehaviour
{
    private List<GameObject> abilityTargets = new List<GameObject>();

    public List<GameObject> AbilityTargets { get { return abilityTargets; } }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "AbilityTarget")
        {
            abilityTargets.Add(other.gameObject);
            other.gameObject.AddComponent<Outline>();
            other.gameObject.AddComponent<LineRenderer>().material = new Material(Shader.Find("Legacy Shaders/Particles/Alpha Blended Premultiply"));
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "AbilityTarget")
        {
            abilityTargets.Remove(other.gameObject);
            Destroy(other.gameObject.GetComponent<Outline>());
            Destroy(other.gameObject.GetComponent<LineRenderer>());
        }
    }
}
