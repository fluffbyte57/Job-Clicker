using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class ClickerMain : MonoBehaviour
{
    public TMP_Text moneyText;
    //[SerializeField] float Jobs = GameData.Jobs;
    //[SerializeField] float cps = GameData.cps;
    //[SerializeField] float multiplier = GameData.multiplier;
    //[SerializeField] bool isACon = GameData.isAutoClickUnlocked;

    void Start()
    {
        updateText();
    }

    void Update()
    {
        if (GameData.isAutoClickUnlocked)
        {
            GameData.Jobs += GameData.cps * GameData.multiplier * Time.deltaTime;
            updateText();
        }
        
    }
    void updateText()
    {
        moneyText.text = "" + Mathf.FloorToInt(GameData.Jobs);
    }
    public void ClickJob(){
        //Debug.Log(GameData.Jobs);
        GameData.Jobs += GameData.cps * GameData.multiplier;
        updateText();
        //Debug.Log(GameData.Jobs);
    }
    
}
