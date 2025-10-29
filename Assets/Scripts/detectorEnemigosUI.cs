using UnityEngine;

public class detectorEnemigosUI : MonoBehaviour
{
    public GameObject prefabDestruido;
    public contadorMuertes contadorDeEnemigosMuertos; //Arrastrar desde el Inspector


    void Start()
    {

    }

    void Update()
    {



    }

    public void RecibirDisparo()
    {

        GameObject destruido = Instantiate(prefabDestruido, transform.position, transform.rotation); // Misma posici?n el fragmentado y el mono entero
        Rigidbody[] fragmentos = destruido.GetComponentsInChildren<Rigidbody>(); // Cogemos todos los fragmentos del objeto fragmentado

        foreach (Rigidbody rb in fragmentos)
        {

            rb.AddExplosionForce(20f, transform.position, 5f, 1f, ForceMode.Impulse);

        }

        Destroy(destruido, 5f);
    }

    void Morir()
    {
        //Suma una muerte usando la referencia directa
        if (contadorDeEnemigosMuertos != null)
        {
            contadorDeEnemigosMuertos.SumaMuerte();
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bala"))
        {

            RecibirDisparo();

            //Llama al contador usando la referencia pública
            //Si este script esta en la escena en algún elemento, entra en la escena y aplica dicho script

            if (contadorDeEnemigosMuertos != null)
            {
                contadorDeEnemigosMuertos.SumaMuerte();
            }


            // Destruir bala y enemigo
            Destroy(other.gameObject);
            Destroy(gameObject);




        }

    }
}
