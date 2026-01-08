using UnityEngine;
using TMPro;

public class DistanceCounter : MonoBehaviour
{
    public TMP_Text distanceText;
    public TMP_Text distanceText2;

    [Header("Settings")]
    public float metersPerSecond = 1f;

    private float distance;
    private bool isRunning;

    void OnEnable()
    {
        distance = 0f;
        isRunning = true;
        UpdateText();
    }

    void Update()
    {
        if (!isRunning) return;

        distance += metersPerSecond * Time.deltaTime;
        UpdateText();
    }

    void UpdateText()
    {
        int d = Mathf.FloorToInt(distance);
        distanceText.text = d.ToString();
        distanceText2.text = d.ToString();
    }

    public void Stop()
    {
        isRunning = false;
    }

    public int GetDistance()
    {
        return Mathf.FloorToInt(distance);
    }
}
