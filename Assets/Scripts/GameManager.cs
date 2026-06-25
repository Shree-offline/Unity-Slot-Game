using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro; // Standard high-performance UI text rendering

public class GameManager : MonoBehaviour 
{
    [Header("Reel Configuration")]
    [SerializeField] private Reel[] reels;
    [SerializeField] private float baseSpinTime = 1.5f;
    [SerializeField] private float reelDelay = 0.5f; // Duration separation between stops

    [Header("UI Component Wiring")]
    [SerializeField] private Button spinButton;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private TextMeshProUGUI balanceText;

    [Header("Economy System Settings")]
    [SerializeField] private int currentBalance = 100;
    [SerializeField] private int spinCost = 10;
    [SerializeField] private int jackpotReward = 100;

    private void Start()
    {
        // Enforce solid initial UI states
        UpdateBalanceUI();
        if (resultText != null) resultText.text = "Press SPIN to Play!";
        
        // Programmatic connection to keep things stable if Inspector drops reference
        if (spinButton != null)
        {
            spinButton.onClick.AddListener(SpinReels);
        }
    }

    public void SpinReels() 
    {
        // Guard check: Halt operations if player cannot afford a game loop
        if (currentBalance < spinCost)
        {
            if (resultText != null) resultText.text = "❌ Insufficient Credits!";
            return;
        }

        // Commit balance deductions instantly upon click action
        currentBalance -= spinCost;
        UpdateBalanceUI();

        spinButton.interactable = false;
        if (resultText != null) resultText.text = "Spinning...";
        
        StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine() 
    {
        // 1. Fire up execution sequences across ALL individual modules simultaneously
        for (int i = 0; i < reels.Length; i++) 
        {
            float totalDuration = baseSpinTime + (i * reelDelay);
            StartCoroutine(reels[i].Spin(totalDuration));
        }

        // 2. Active safety loop waits on the status flag of the final reel object
        if (reels != null && reels.Length > 0)
        {
            while (reels[reels.Length - 1].IsSpinning) 
            {
                yield return null; 
            }
        }

        // 3. Process algorithmic evaluation checks ONLY after physical movement yields
        CheckWin();
        
        // 4. Evaluate retry conditions before enabling execution loops back to user
        if (currentBalance >= spinCost)
        {
            spinButton.interactable = true;
        }
        else
        {
            if (resultText != null) resultText.text = "💀 Game Over! Restart to try again.";
        }
    }

    private void CheckWin() 
    {
        if (reels == null || reels.Length == 0) return;

        int standardTarget = reels[0].GetResult();
        bool outcomeIsWin = true;
        
        // Scan array matrix data for mismatched variances
        for (int i = 1; i < reels.Length; i++) 
        {
            if (reels[i].GetResult() != standardTarget) 
            {
                outcomeIsWin = false;
                break;
            }
        }

        // Distribute payout and update message states
        if (outcomeIsWin)
        {
            currentBalance += jackpotReward;
            if (resultText != null) resultText.text = $"🎉 JACKPOT! +${jackpotReward}";
            UpdateBalanceUI();
        }
        else
        {
            if (resultText != null) resultText.text = "❌ Try Again!";
        }
    }

    private void UpdateBalanceUI()
    {
        if (balanceText != null)
        {
            balanceText.text = $"Credits: ${currentBalance}";
        }
    }
}