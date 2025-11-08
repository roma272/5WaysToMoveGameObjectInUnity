using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class RigidbodySetVelocity : MonoBehaviour
{
    public float forceMult = 200f;
    private Rigidbody rb;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.useGravity = false;
        rb.linearVelocity = transform.forward * Time.deltaTime * forceMult;
    }
}
