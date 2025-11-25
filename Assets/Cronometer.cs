using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using TMPro;


public class Cronometer : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI crono;
    [SerializeField] private float time;

    private int TimeSeconds;
    private int TimeMinutes;
    private int TimeDecimalSeconds;

    void Update()
    {
        cronometer();
    }

    public void cronometer()
    {
        time += Time.deltaTime;

        TimeMinutes = Mathf.FloorToInt(time / 60);
        TimeSeconds = Mathf.FloorToInt(time % 60);
        TimeDecimalSeconds = Mathf.FloorToInt((time % 1) * 100);

        crono.text = string.Format("{0:00}:{1:00}:{2:00}", TimeMinutes, TimeSeconds, TimeDecimalSeconds);
    }
}
