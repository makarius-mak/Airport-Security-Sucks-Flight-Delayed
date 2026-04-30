using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class Object : MonoBehaviour
{
    [Header("Physics Settings")]
    public bool useGravity = true;
    public Rigidbody rigidbodyOptional;
    public bool useCollider = true;
    public Collider colliderOptional;
    public bool interactsWithConveyorBelts = true;
    public bool debugLogInteractionsWithConveyorBelts = true;
    public float conveyorSpeedMultiplier = -100f;
    public float capMultiplier = 2.7f;

    [Header("Player Interaction Settings")]
    public bool canBePickedUp = true;
    public bool canBeBoofed = true;


    private void Update()
    {
        if (rigidbodyOptional != null)
        {
            rigidbodyOptional.useGravity = useGravity;
        }
        if (colliderOptional != null)
        {
            colliderOptional.enabled = useCollider;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (interactsWithConveyorBelts && collision.gameObject.CompareTag("ConveyorBelt") && debugLogInteractionsWithConveyorBelts && rigidbodyOptional != null)
        {
            Debug.Log("yep");
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("ConveyorBelt") && interactsWithConveyorBelts && rigidbodyOptional != null)
        {
            ConveyorBeltComponent conv = collision.gameObject.GetComponent<ConveyorBeltComponent>();

            rigidbodyOptional.maxLinearVelocity = conv.conveyorSpeed * capMultiplier;
            rigidbodyOptional.maxAngularVelocity = 0f;
            rigidbodyOptional.freezeRotation = true;
            Debug.Log("enable cap");

            if (debugLogInteractionsWithConveyorBelts)
            {
                Debug.Log("moving on conveyor with speed: " + conv.conveyorSpeed);
            }
            if (rigidbodyOptional != null)
            {
                rigidbodyOptional.AddForce(new Vector3(collision.transform.forward.x * conv.conveyorSpeed * conveyorSpeedMultiplier, 0f, collision.transform.forward.z * conv.conveyorSpeed * conveyorSpeedMultiplier), ForceMode.Force);
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (interactsWithConveyorBelts && rigidbodyOptional != null)
        {
            rigidbodyOptional.maxLinearVelocity = 123f;
            rigidbodyOptional.maxAngularVelocity = 123f;
            rigidbodyOptional.freezeRotation = false;
            Debug.Log("reset cap");
            if (interactsWithConveyorBelts && collision.gameObject.CompareTag("ConveyorBelt") && debugLogInteractionsWithConveyorBelts)
            {
                Debug.Log("nope");
            }
        }
    }
}

