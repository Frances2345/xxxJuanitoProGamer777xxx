using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using TMPro;


public class Cronometer : MonoBehaviour
{
    [SerializeField] public TextMeshPro crono;
    [SerializeField] private float time;
    [SerializeField] private GameObject TimeEnded;

    private int TimeSeconds;
    private int TimeMinutes;
    private int TimeDecimalSeconds;

    public void cronometer()
    {
        if (!TimeEnded)
        {
            time += Time.deltaTime;
        }


        TimeMinutes = Mathf.FloorToInt(time / 60);
        TimeSeconds = Mathf.FloorToInt(time % 60);
        TimeDecimalSeconds = Mathf.FloorToInt(time % 1) * 100;

        crono.text = string.Format("{0:00}:{1:00}:{2:00}", TimeMinutes, TimeSeconds, TimeDecimalSeconds);

        if(time <= 0)
        {
            time = 0;
            TimeEnded.SetActive(true);
        }
    }

    void Update()
    {
        cronometer();
    }
}
