using UnityEngine;

public class ColetarItems : MonoBehaviour
{

    public int itemVida = 5;

    Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();

        if (itemVida > 0)
        {

            Debug.Log("Salvamento automático");
        }
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }
}
