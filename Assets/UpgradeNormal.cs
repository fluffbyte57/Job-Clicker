using System;
using Unity.VisualScripting;
using UnityEngine;

public class UpgradeNormal : MonoBehaviour
{

    //[SerializeField] float Jobs = GameData.Jobs;
    //[SerializeField] float cps = GameData.cps;
    //[SerializeField] float multiplier = GameData.multiplier;
    //[SerializeField] bool isACon = GameData.isAutoClickUnlocked;



    [SerializeField] float price = 15;
    [SerializeField] float itemMult = 1.5f;

    public void onBuy()
    {
        if (GameData.Jobs == price || GameData.Jobs >= price){
            GameData.Jobs -= price;
            GameData.multiplier += itemMult;
            if (GameData.isAutoClickUnlocked == false)
            {
                GameData.isAutoClickUnlocked = true;
            }
            else
            {
                return;
            }
        }
        else
        {
            Debug.Log(GameData.Jobs);
            return;
        }
    }
}
