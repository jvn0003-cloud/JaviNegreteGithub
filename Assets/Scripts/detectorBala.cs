using System.Runtime.CompilerServices;
using UnityEngine;

public class detectorBala : MonoBehaviour
{

    public GameObject prefabDestruido;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void RecibirDisparo()
    {
        GameObject destruido = Instantiate(prefabDestruido, transform.position, transform.rotation);
        Rigidbody[] fragmentos = destruido.GetComponentsInChildren<Rigidbody>();

        foreach (Rigidbody rb in fragmentos)
        {
            rb.AddExplosionForce(20f, transform.position, 5f, 1f, ForceMode.Impulse);
        }

        Destroy(destruido, 5f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bala"))
        {
            RecibirDisparo();

            // Luego destruir bala y enemigo
            Destroy(gameObject);
            Destroy(gameObject);
        }
    }
}
