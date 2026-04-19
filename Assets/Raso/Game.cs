using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Game : MonoBehaviour
{
    static public Game Instance => _instance;
    static private Game _instance;
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            _instance = this;
        }
    }
    public bool isTesting;
    [Header("Ref Data")]
    public Text baseTip;
    public Text subTip;
    public Transform levelParent;
    public Camera cam;
    public Button startBtn;
    public Text title;
    //public Dropdown dropdownButton;
    public List<GameObject> levelList;
     [Header("Runtime Data")]
    public int curLevelIndex;
    public GameObject curLevel;
    void Start()
    {
        //curLevelIndex = 0; // By Inspector
        if (!isTesting)
        {
            title.gameObject.SetActive(true);
            startBtn.gameObject.SetActive(true);
            baseTip.text = "";
            subTip.text = "";
            startBtn.onClick.AddListener(()=>
            {
                title.gameObject.SetActive(false);
                startBtn.interactable = false;
                startBtn.gameObject.SetActive(false);
                LoadLevel(curLevelIndex);
            });
        }
        
    }
    public void TriggerLevelEnd(bool isWin)
    {
        if (isTesting)
        {
            Debug.Log("TriggerLevelEnd: " + isWin);
            return;
        }
        if (isWin)
        {
            subTip.text = "Great! Click any block to Next";
            curLevelIndex++;
        }
        else
        {
            subTip.text = "No More Step! Click any block to Restart";
        }
    }
    public void TriggerLevelChange(int cmd,int index)
    {
        baseTip.text = "Steps Remain：" + cmd;
        if (isTesting)
        {
            Debug.Log("TriggerLevelChange: " + cmd);
            return;
        }
        if (cmd == -1) //Restart
        {
            LoadLevel(curLevelIndex);
            return;
        }
        if (cmd == -2) //Next
        {
            LoadLevel(curLevelIndex);           
            return;
        }

    }
    public void LoadLevel(int index)
    {
        if (curLevel != null)
        {
            Destroy(curLevel);
        }
        if (index >= levelList.Count)
        {
            Debug.Log("No more levels!");
            baseTip.text = "You passed all puzzle, thanks for your play";
            return;
        }
        curLevel = Instantiate(levelList[index], levelParent);
        Level levelScript = curLevel.GetComponentInChildren<Level>();
        levelScript.levelIndex = index;      
        baseTip.text = "Steps Remain：" + levelScript.stepMax;
        subTip.text = "Start with a Green Point";
        cam.orthographicSize = levelScript.cameraSize;
    }
}
