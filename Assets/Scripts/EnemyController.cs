using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyController : MonoBehaviour
{
    public float speedRotation;
    public float stoppingDistance;

    private float enemyDistanceAcceleration;
    private Rigidbody thisRB;
    private Animator thisAnimator; 
    private CapsuleCollider thiscollider; 

    private Rigidbody playerRigidbody;

    private bool dead;

    private void Start()
    {
        thisRB = GetComponent<Rigidbody>();
        thisAnimator = GetComponent<Animator>();
        thiscollider = GetComponent<CapsuleCollider>();
        playerRigidbody = GetComponentInParent<GameManager>().playerRB;
        enemyDistanceAcceleration = thisAnimator.GetFloat("Velocity");
    }

    private void Update()
    {
        enemyLookAtPlayer();
        enemyMoveToPlayer();
    }

    public void Kill()
    {
        thisRB.isKinematic = true;
        thisAnimator.enabled = false;
        thiscollider.enabled = false;
        transform.GetComponentInChildren<Rigidbody>().isKinematic = false;
        dead = true;
        this.GetComponent<EnemyController>().enabled = false;
    }

    void enemyLookAtPlayer()
    {
        Vector3 direction = playerRigidbody.transform.position - transform.position;
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, speedRotation * Time.deltaTime);
    }

    void enemyMoveToPlayer()
    {
        transform.position = Vector3.MoveTowards(transform.position, playerRigidbody.transform.position, enemyDistanceAcceleration * Time.deltaTime);
    }
}
