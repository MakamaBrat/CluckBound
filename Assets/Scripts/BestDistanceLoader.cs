using UnityEngine;
using TMPro;

public class BestDistanceLoader : MonoBehaviour
{
    public TMP_Text bestText;

    [Header("Record Views")]
    public GameObject newRecordView;
    public GameObject noRecordView;
    public GameObject normalView;

    [Header("Distance Source")]
    public DistanceCounter distanceCounter;

    private const string BEST_KEY = "BEST_DISTANCE";

    private void OnEnable()
    {
        int best = PlayerPrefs.GetInt(BEST_KEY, 0);
        int current = distanceCounter.GetDistance();

        // выключаем всё
        if (newRecordView) newRecordView.SetActive(false);
        if (noRecordView) noRecordView.SetActive(false);
        if (normalView) normalView.SetActive(false);

        // вообще нет рекорда
        if (best == 0 && current == 0)
        {
            bestText.text = "0";
            if (noRecordView) noRecordView.SetActive(true);
            return;
        }

        // 🔥 НОВЫЙ РЕКОРД
        if (current > best)
        {
            PlayerPrefs.SetInt(BEST_KEY, current);
            PlayerPrefs.Save();

            bestText.text = current.ToString();
            if (newRecordView) newRecordView.SetActive(true);
        }
        else
        {
            bestText.text = best.ToString();
            if (normalView) normalView.SetActive(true);
        }
    }
}
