using UnityEngine;
using TMPro;

public class CPSupdater : MonoBehaviour
{
    public TMP_Text cpsText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    

    // Update is called once per frame
    void Update()
    {
        cpsText.text = "" + Mathf.Floor(GameData.cps*GameData.multiplier);
    }
    void Start()
    {
        cpsText.text = "" + Mathf.Floor(GameData.cps);
    }
}
