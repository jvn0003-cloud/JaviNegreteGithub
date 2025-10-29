using UnityEngine;
using TMPro;

public class contadorMuertes : MonoBehaviour
{

    public TextMeshProUGUI textoContador; //Texto que muestra las muertes
    public GameObject mensajeFinal; //Panel o texto final del Canvas
    public int muertesObjetivo = 4;

    public int muertes = 0;

    void Start()
    {
        ActualizarTexto();
        //Empieza oculto
        if (mensajeFinal != null)
            mensajeFinal.SetActive(false);

    }
    void Update()
    {

    }

    public void SumaMuerte()
    {
        muertes++;
        ActualizarTexto();

        if (muertes >= muertesObjetivo)
            MostrarMensajeFInal();
    }

    private void ActualizarTexto()
    {
        textoContador.text = "Muertes: " + muertes;
    }

    private void MostrarMensajeFInal()
    {
        if (mensajeFinal != null)
            mensajeFinal.SetActive(true);
    }
}
