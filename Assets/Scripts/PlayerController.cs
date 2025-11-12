using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public int vida = 3;
    public int quantItens;
    public float posicaoX;
    public float posicaoY;
    public float posicaoZ;

    public float speed;
    public GameObject autoSaveTxt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W)) { transform.Translate(Vector2.up * Time.deltaTime * speed); }
        if (Input.GetKey(KeyCode.A)) { transform.Translate(Vector2.left * Time.deltaTime * speed); }
        if (Input.GetKey(KeyCode.S)) { transform.Translate(Vector2.down * Time.deltaTime * speed); }
        if (Input.GetKey(KeyCode.D)) { transform.Translate(Vector2.right * Time.deltaTime * speed); }

        posicaoX = gameObject.transform.position.x;
        posicaoY = gameObject.transform.position.y;
        posicaoZ = gameObject.transform.position.z;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Dano"))
        {
            vida--;
            autoSaveTxt.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Item"))
        {
            Destroy(collision.gameObject);
            quantItens++;
            autoSaveTxt.SetActive(true);
        }
    }
}
