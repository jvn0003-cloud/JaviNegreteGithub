using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movimientomonos : MonoBehaviour
{
    public Vector3 rotacionItem;
    public float velocidadRotacion;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(rotacionItem * Time.deltaTime * velocidadRotacion);
    }
}