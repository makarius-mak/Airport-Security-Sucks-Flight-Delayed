using UnityEngine;

public class ScanBag : MonoBehaviour
{
    public MeshRenderer signal;
    public float resetTime = 2f;
    public AudioClip detectedClip, undetectedClip;
    public AudioSource source;
    public float timer = 0f;

    public void OnTriggerEnter(Collider other)
    {
        Debug.Log("trigger hit: " + other.name + " tag: " + other.tag);
        if (other.CompareTag("Bag"))
        {
            foreach (Transform item in other.GetComponentInChildren<Transform>())
            {
                Debug.Log(item.name);
                if (item.CompareTag("Contraband"))
                {
                    timer = 0f;
                    signal.material.color = Color.red;
                    source.PlayOneShot(detectedClip);
                    return;
                }
                else
                {
                    timer = 0f;
                    signal.material.color = Color.green;
                    source.PlayOneShot(undetectedClip);
                    return;
                }
            }
        }
        else
        {
            if ((other.CompareTag("Prop")))
            {
                timer = 0f;
                signal.material.color = Color.red;
                source.PlayOneShot(detectedClip);
            }
        }
    }

    public void FixedUpdate()
    {
        if (timer > resetTime)
        {
            signal.material.color = Color.black;
            timer = 0f;
        }
        else
        {
            timer += Time.fixedDeltaTime;
        }
    }
}
