using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RaycastGun : MonoBehaviour
{
    public LineRenderer line;
    public float lineFadeSpeed;
    public LayerMask mask;
    public float knockbackForce = 10;
    public InputActionReference attack;

    void Update()
    {
        line.startColor = new Color(line.startColor.r, line.startColor.g, line.startColor.b, line.startColor.a - Time.deltaTime * lineFadeSpeed);
        line.endColor = new Color(line.endColor.r, line.endColor.g, line.endColor.b, line.endColor.a - Time.deltaTime * lineFadeSpeed);

        if (attack.action.WasPressedThisFrame())
        {
            RaycastHit hit;
            if (Physics.Raycast(transform.position, transform.forward, out hit, 1000, mask))
            {
                hit.transform.GetComponent<Rigidbody>().AddForce(transform.forward * knockbackForce, ForceMode.Impulse);
                if (hit.transform.gameObject.layer == LayerMask.NameToLayer("Enemy"))
                {
                    hit.transform.GetComponent<EnemyController>().Kill();
                }

                line.startColor = new Color(line.startColor.r, line.startColor.g, line.startColor.b, 1);
                line.endColor = new Color(line.endColor.r, line.endColor.g, line.endColor.b, 1);

                line.SetPosition(0, transform.position);
                if (hit.transform.position != null)
                {
                    line.SetPosition(1, hit.transform.position);
                }
                else
                {
                    line.SetPosition(1, transform.position + Vector3.forward * 1000);
                }
            }
        }
    }
}
