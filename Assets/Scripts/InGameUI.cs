using TMPro;
using UnityEngine;

public class InGameUI : MonoBehaviour
{

    [SerializeField] TMP_Text coinsTextObject;

    private void Start()
    {
        // coinsTextObject.text = "Hello! Welcome to play my game";
    }

    public void UpdateCoinText(int coins)
    {
        coinsTextObject.text = $"Coins collected: {coins}";
    }


}
