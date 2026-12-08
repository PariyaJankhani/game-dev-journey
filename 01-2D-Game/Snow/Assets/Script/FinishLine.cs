using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{

    [SerializeField] ParticleSystem finishParticle;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Player");
        if(collision.gameObject.layer == layerIndex)
        {
            finishParticle.Play();
            Invoke("ReloadScene", 1f);

        }
    }


    void ReloadScene()
    {
        SceneManager.LoadScene(0);

    }

}

