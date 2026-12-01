using JetBrains.Annotations;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class Inventory : MonoBehaviour
{

    [SerializeField] int Coins;
    [SerializeField] InGameUI ui;

    public void AddCoin()
    {
        Coins++;

        // Update the UI
        ui.UpdateCoinText(Coins);


    }




}
