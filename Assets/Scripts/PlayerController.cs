using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed;
    public float speedRotation;
    public Transform target;
    public Rigidbody rb;
    
    private Collider[] enemyRBS;
    public LayerMask enemyLayermask;

    private Vector3 moveSpeed;

    public InputActionReference move;
    // public InputActionReference grenade;

    private void Update()
    {
        lookAtEnemy();
    }

    void FixedUpdate()
    {
        moveSpeed = move.action.ReadValue<Vector2>();
        moveSpeed = new Vector3(moveSpeed.x, 0f, moveSpeed.y) * 0.5f;
        if(moveSpeed == Vector3.zero && rb.linearVelocity != Vector3.zero)
        {
            moveSpeed = -rb.linearVelocity * 0.5f;
        }
        rb.linearVelocity += moveSpeed; 
    }

    void lookAtEnemy() {
        Vector3 direction;
       enemyRBS = Physics.OverlapSphere(transform.position, 200, enemyLayermask);
        if (enemyRBS.Length != 0)
        {
             direction = enemyRBS[0].transform.position - transform.position;
        }
        else
        {
            direction = transform.position;
        }
       Quaternion targetRotation = Quaternion.LookRotation(direction);
       transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, speedRotation * Time.deltaTime);
    }
}
