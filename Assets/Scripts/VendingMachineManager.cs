using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VendingMachine : MonoBehaviour
{
    [Header("Bibite (nome e prezzo)")]
    public string[] drinkNames  = { "CocaCola", "Fanta", "Pepsi", "Sprite", "Acqua", "Redbull", "Tonica", "Limonata" };
    public float[]  drinkPrices = { 1.50f,  1.50f, 1.40f, 1.50f, 1.10f, 1.80f, 1.20f, 1.30f };

    [Header("UI")]
    public TextMeshProUGUI displayText;  // testo LCD
    public TextMeshProUGUI creditText;   // testo credito
    public TextMeshProUGUI outputText;   // uscita prodotto

    private float credit = 0f; 

    //Parte con nessun prodotto selezionato
     private void Awake()
    {
        outputText.text = "- Uscita prodotto -";
    }

    private int   selectedIndex = -1;   // -1 = nessuna bibita selezionata

    // Chiamato dai pulsanti moneta (es. +0.50, +1.00)
    public void InsertCoin(float amount)
    {
        credit += amount;
        credit = Mathf.Round(credit * 100f) / 100f;
        creditText.text = $"Credito: €{credit:F2}";
        displayText.text = "Seleziona una bibita";
    }

    // Chiamato dai pulsanti bibita (passa l'indice: 0, 1, 2...)
    public void SelectDrink(int index)
    {
        selectedIndex = index;
        displayText.text = $"Selezionato: {drinkNames[index]} (€{drinkPrices[index]:F2})";
    }

    // Chiamato dal pulsante "Reset"
    public void Reset()
    {
        credit = 0f;
        selectedIndex = -1;
        displayText.text = "Inserisci monete";
        creditText.text  = "Credito: €0.00";
        outputText.text  = "- Uscita prodotto -";
    }
 

    // Chiamato dal pulsante "Acquista"
    public void Buy()
    {
        if (selectedIndex < 0)
        {
            displayText.text = "Scegli una bibita!";
            return;
        }

        float price = drinkPrices[selectedIndex];

        if (credit < price)
        {
            displayText.text = $"Credito insufficiente! Mancano €{(price - credit):F2}";
            return;
        }

        credit -= price;
        credit = Mathf.Round(credit * 100f) / 100f;

        displayText.text = $"Erogato: {drinkNames[selectedIndex]}! Resto: €{credit:F2}";
        creditText.text  = $"Credito: €{credit:F2}";
        outputText.text  = $">> {drinkNames[selectedIndex]} <<";

        // Reset selezione
        selectedIndex = -1;
    }
}