using UnityEngine;

public class Delivery : MonoBehaviour
{
    bool hasPackage;
    [SerializeField] float destroyDelay = 0.5f;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Drop") && !hasPackage)
        {
            Debug.Log("Package delivered");
            hasPackage = true;
            GetComponent<ParticleSystem>().Play();
            Destroy(collision.gameObject, destroyDelay);
        }

        if (collision.CompareTag("Flower") && hasPackage)
        {
            Debug.Log("Package colliderd to stone");
            hasPackage = false;
            GetComponent<ParticleSystem>().Stop();
        }


    }

   
    }
