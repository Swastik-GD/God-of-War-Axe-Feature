using UnityEngine;

public class Weapon : MonoBehaviour
{

    public bool activated = false;
    private Rigidbody rb;
    [SerializeField] float rotationSpeed = 100f;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if(activated)
        {
            transform.localEulerAngles += Vector3.forward * rotationSpeed * Time.deltaTime;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("Environment"))
        {
            rb.isKinematic = true;
            activated = false;
        }
    }
}
