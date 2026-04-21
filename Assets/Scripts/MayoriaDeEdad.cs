using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MayoriaDeEdad : MonoBehaviour
{
    public TMP_InputField input_es_mayor;
    public TextMeshProUGUI txt_resultado;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void ShowLegalAge(){

        txt_resultado.text = input_es_mayor.text;
    }
}
