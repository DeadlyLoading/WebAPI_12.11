using TMPro;
using UnityEngine;

public class ShowStats : MonoBehaviour
{
    public bool UiEnabled;
    public PlayerController player;
    public GameObject canvastexto;
    public TextMeshProUGUI vidaText;
    public TextMeshProUGUI itensText;
    public TextMeshProUGUI posText;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            UiEnabled = !UiEnabled;
        }

        if(!UiEnabled)
        {
            canvastexto.SetActive(false);
        }
        else
        {
            canvastexto.SetActive(true);
            ShowPlayerStats();
        }
    }

    void ShowPlayerStats()
    {
        vidaText.text = "vida: " + player.vida;
        itensText.text = "itens coletados: " + player.quantItens;
        posText.text = "posição atual X: " + player.posicaoX + " Y: " + player.posicaoY + " Z: " + player.posicaoZ;
    }
}
