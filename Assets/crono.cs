using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class crono : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI cronometer;
    [SerializeField] public TextMeshProUGUI lapTimesDisplay;

    [SerializeField] private float time;
    [SerializeField] private float timeScale = 1.0f;
    private bool isPaused = false;

    private int TimeSeconds;
    private int TimeMinutes;
    private int TimeDecimalSeconds;

    private List<float> lapTimes = new List<float>();

    void Update()
    {
        CRONOMETRO();
    }

    public void CRONOMETRO()
    {
        if (!isPaused)
        {
            time += Time.deltaTime * timeScale;
        }

        TimeMinutes = Mathf.FloorToInt(time / 60);
        TimeSeconds = Mathf.FloorToInt(time % 60);
        TimeDecimalSeconds = Mathf.FloorToInt((time % 1) * 100);

        cronometer.text = string.Format("{0:00}:{1:00}:{2:00}", TimeMinutes, TimeSeconds, TimeDecimalSeconds);
    }

    public void Duplicar()
    {
        timeScale *= 2.0f;
    }

    public void Realentizar()
    {
        if (timeScale > 0.1f)
        {
            timeScale /= 2.0f;
        }
    }

    public void Pausa()
    {
        isPaused = true;
    }

    public void Resumir()
    {
        isPaused = false;
    }

    public void RecordLapTime()
    {
        lapTimes.Add(time);
        UpdateLapTimeDisplay();
    }

    private void UpdateLapTimeDisplay()
    {
        string display = "Lap Times:\n";

        for (int i = 0; i < lapTimes.Count; i++)
        {
            float lapTime = lapTimes[i];

            int lapMins = Mathf.FloorToInt(lapTime / 60);
            int lapSecs = Mathf.FloorToInt(lapTime % 60);
            int lapDecs = Mathf.FloorToInt((lapTime % 1) * 100);

            display += string.Format("Lap {0}: {1:00}:{2:00}:{3:00}\n", i + 1, lapMins, lapSecs, lapDecs);
        }

        if (lapTimesDisplay != null)
        {
            lapTimesDisplay.text = display;
        }
    }
}