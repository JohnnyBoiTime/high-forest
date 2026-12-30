using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CameraHud : MonoBehaviour
{

    public TMP_Text recText;

    void Start()
    {
    }


    // Update is called once per frame
    void Update()
    {
        bool showRec = Mathf.FloorToInt(Time.time * 2f) % 2 == 0;

        recText.text = showRec ? "<color=#FF0000>●</color> REC" : "<color=#FF0000>●</color>"; 
    }


}
