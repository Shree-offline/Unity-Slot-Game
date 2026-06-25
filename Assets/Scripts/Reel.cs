using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Reel : MonoBehaviour 
{
    [Header("UI Components")]
    [SerializeField] private Image symbolImage;

    [Header("Symbol Assets")]
    [SerializeField] private Sprite[] symbols;
    
    private int finalIndex;
    private bool isSpinning = false;

    // Public property allowing the GameManager to safely query status
    public bool IsSpinning => isSpinning;

    public IEnumerator Spin(float spinTime) 
    {
        // Safety guard clause against unassigned fields in Inspector
        if (symbols == null || symbols.Length == 0 || symbolImage == null)
        {
            Debug.LogError($"[Reel] References are missing on: {gameObject.name}");
            yield break;
        }

        isSpinning = true;
        float elapsed = 0f;
        float baseInterval = 0.04f; // Maximum speed interval

        while (elapsed < spinTime) 
        {
            // Display a random temporary symbol while spinning
            symbolImage.sprite = symbols[Random.Range(0, symbols.Length)];
            
            // Advanced Easing: Gradually increases delay to simulate deceleration
            float progress = elapsed / spinTime;
            float currentInterval = Mathf.Lerp(baseInterval, 0.25f, progress * progress);

            yield return new WaitForSeconds(currentInterval);
            elapsed += currentInterval;
        }

        // Lock down the definitive final calculated outcome
        finalIndex = Random.Range(0, symbols.Length);
        symbolImage.sprite = symbols[finalIndex];
        isSpinning = false;
    }

    public int GetResult() 
    {
        return finalIndex;
    }
}