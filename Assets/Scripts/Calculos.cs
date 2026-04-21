using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Calculos : MonoBehaviour
{
    public int num1 = 9;
    public int num2 = 12;
    public int resultado;
    // Start is called before the first frame update
    void Start()
    {
    }
    public void calculos(){
        resultado = num1 + num2;
        Debug.Log(resultado);
    }
}
