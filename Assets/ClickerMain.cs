using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class ClickerMain : MonoBehaviour
{
    public TMP_Text moneyText;
    public int Jobs = 0;
    public int cps = 1;
    public int multiplier1 = 1;


    void Start()
    {
        updateText();
    }

    void updateText()
    {
        moneyText.text = "Jobs: " + Jobs;
    }
    public void AddClick(){
        Jobs += cps * multiplier1;
        updateText();
    }
}
