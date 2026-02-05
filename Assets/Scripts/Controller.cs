using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework.Constraints;
using Unity.VisualScripting;
using UnityEngine;

public class Controller : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 move; // The Vector3 produced by the user's input.
    private List<GameObject> abilityTargets;
    public Transform activeRespawn;
    public bool hardmode = false;
    public bool isDead = false;
    private float abilityRange;
    public float baseMoveSpeed;
    public float moveForce;
    public bool allowX = true;
    public bool allowZ = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = activeRespawn.position;
        rb = GetComponent<Rigidbody>();
        abilityTargets = GetComponentInChildren<AbilityHandling>().AbilityTargets;
        abilityRange = GameObject.Find("AbilityTrigger").GetComponent<SphereCollider>().radius;
    }

    // FixedUpdate is called once per physics tick
    void FixedUpdate()
    {
        Vector3 tempVel = rb.linearVelocity;

        if (Math.Abs(rb.linearVelocity.x) < baseMoveSpeed && move.x != 0)
        {
            tempVel.x = move.x * baseMoveSpeed;
        }

        if (Math.Abs(rb.linearVelocity.z) < baseMoveSpeed && move.z != 0)
        {
            tempVel.z = move.z * baseMoveSpeed;
        }

        rb.linearVelocity = tempVel;
        rb.AddForce(move*moveForce);
    }

    // Update is called once per frame
    void Update()
    {
        move = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical")); // The move direction of the Player ("Horizontal" is x-movement and "Vertical" is z-movement).

        if (!allowX)
        {
            move.x = 0;
        }

        if (!allowZ)
        {
            move.z = 0;
        }

        if (Input.GetButtonDown("Jump"))
        {
            UseAbility();
        }

        DrawOrbLines();
    }

    void UseAbility()
    {
        foreach (GameObject target in abilityTargets)
        {
            AbilityMod mod = target.GetComponent<AbilityMod>();
            rb.AddForce((mod.proximityMultiplier*(1.13f - Vector3.Distance(this.transform.position, target.transform.position)/abilityRange) + mod.baseForce) * Vector3.Normalize(this.transform.position - target.transform.position), ForceMode.Impulse);
        }
    }

    void DrawOrbLines()
    {
        foreach (GameObject target in abilityTargets)
        {
            LineRenderer lr = target.GetComponent<LineRenderer>();
            lr.startColor = target.GetComponent<Renderer>().material.color;
            lr.endColor = Color.red;
            lr.startWidth = 0.2f;
            lr.endWidth = 0.4f;

            lr.SetPosition(0, target.transform.position);
            lr.SetPosition(1, this.transform.position);
        }
    }
}
