using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PointManager : MonoBehaviour
{
    public int points;
    public int puissance;
    public int pps;
    public List<int> gamble;
    public TextMeshProUGUI pointTextInUI;
    public TextMeshProUGUI puissancePriceUI;
    public TextMeshProUGUI resultatsDUI;
    public TextMeshProUGUI ppsPriceUI;
    public bool TimeUnlocked;
    void Start()
    {
        StartCoroutine(AddPointInTime());
        TimeUnlocked = false;
        
    }
    public void AddPps()
    {
        if (points >= (pps+1)*10)
        {
            TimeUnlocked = true;
            points -= (pps+1)*10;
            pps += 1;
        }
        
    }

    public void Gambling()
    {
        gamble.Add( Random.Range(1, 10));
        gamble.Add( Random.Range(1, 10));
        gamble.Add( Random.Range(1, 10));
        gamble.Add( Random.Range(1, 10));

    }


    public void AddPoint(int pointsAAjouter)
    {
        points += pointsAAjouter;
    }

    public void AddPuissanceToPoint()
    {
        AddPoint(puissance);
    }

    public void AddPuissance() 
    { 

        if(points>=puissance*10)
        {
            points -= puissance*10;
            puissance += 1;
        }
    }


    public IEnumerator AddPointInTime()
    {
        while (true)
        {
            if(TimeUnlocked == true)
            {
                AddPoint(pps);
            }
            yield return new WaitForSeconds(1);
        }
    }

    void Update()
    {
        pointTextInUI.text = $"Points : {points}";
        puissancePriceUI.text = $"Puissance pour {puissance * 10} points";
        ppsPriceUI.text = $"Points par sec pour {(pps+1) * 10} points";
        resultatsDUI.text = $"dealer {gamble[0]} + {gamble[1]}";

    }
}
