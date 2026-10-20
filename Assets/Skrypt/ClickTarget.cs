using UnityEngine;
using TMPro;

public class ClickTarget : MonoBehaviour
{
    [Header("Ustawienia")]
    public int clicksNeeded = 5;
    
    [Header("UI")]
    public TMP_Text scoreText; // Przeciągnij tutaj TextMeshPro
    
    private int currentClicks = 0;
    private bool isDestroyed = false;

    void Start()
    {
        UpdateDisplay();
    }

    // Ta metoda musi być wywołana ręcznie przez kamerę
    public void OnClicked()
    {
        if (isDestroyed) return;

        currentClicks++;
        UpdateDisplay();

        if (currentClicks >= clicksNeeded)
        {
            DestroyObject();
        }
    }

    void UpdateDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Kliknięcia: {currentClicks} / {clicksNeeded}";
        }
    }

    void DestroyObject()
    {
        isDestroyed = true;
        Debug.Log("WYGRAŁEŚ!");
        Destroy(this);
        Destroy(gameObject, 0.5f);
    }
}