using UnityEngine;
using TMPro;

public class UIController : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField heightInput;
    public GameObject controlPanel;

    [Header("Game References")]
    public TowerBuilder towerBuilder;

    /// <summary>
    /// Called when Start Game button is clicked.
    /// Validates input, builds tower, and hides UI.
    /// </summary>
    public void OnStartButtonClicked()
    {
        // Input validation
        if (string.IsNullOrWhiteSpace(heightInput.text))
        {
            Debug.LogWarning("Please enter a stack height before starting.");
            return;
        }

        if (!int.TryParse(heightInput.text, out int height))
        {
            Debug.LogWarning("Invalid stack height entered.");
            return;
        }

        if (height <= 0)
        {
            Debug.LogWarning("Stack height must be greater than zero.");
            return;
        }

        // Apply height and build tower
        towerBuilder.towerHeight = height;
        towerBuilder.BuildTower();

        // Disable UI panel after starting game
        controlPanel.SetActive(false);
    }
}
