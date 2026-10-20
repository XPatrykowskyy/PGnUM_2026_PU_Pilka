using UnityEngine;

public class CameraClicker : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Lewy przycisk myszy
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            
            // Debug: Sprawdź czy w ogóle coś trafiamy
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                // Szukamy konkretnego skryptu ClickTarget
                var targetScript = hit.collider.GetComponent<ClickTarget>();
                
                if (targetScript != null)
                {
                    // Wywołujemy metodę zliczania
                    targetScript.OnClicked();
                }
                else
                {
                    // Jeśli trafisz w inny obiekt bez tego skryptu, zobaczysz to w konsoli
                    Debug.Log($"Trafiono w: {hit.collider.gameObject.name}, ale brakuje skryptu ClickTarget.");
                }
            }
        }
    }
}