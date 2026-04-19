using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;

public class Level : MonoBehaviour, IPointerDownHandler
{
    [Header("Config Data")]
    public int stepMax;
    public int targetNum;
    public float cameraSize;
    [Header("Ref Data")]
    public Grid baseGrid;
    public Tilemap frameAndTargetTilemap; 
    public Tilemap iconTilemap;
    public Tilemap baseTilemap;
    
    public Tilemap lockerTilemap;
    [Header("Level Data")]
    public List<TileBase> tilesMap_Common;
    public List<TileBase> tilesMap_Edge;
    public List<TileBase> tilesMap_Func;
    [Header("Runtime Data")]
    public int step;
    public int curTargetNum;
    public int levelIndex;
    public bool isWin;
    bool _WinListener;
    public bool isLose;
    public bool isFirst;   
    Vector3Int _positionTemp;
    public void OnPointerDown(PointerEventData eventData)
    {
        Vector3 worldPoint = Camera.main.ScreenToWorldPoint(eventData.position);
        Vector3Int cellPosition = baseGrid.WorldToCell(worldPoint);

        // Check Win/Lose
        if (isWin)
        {
            Debug.Log("Level already won, click to next level!");
            Game.Instance.TriggerLevelChange(-2, levelIndex);
            return;
        }
        if (isLose)
        {
            Debug.Log("Level already lost, click to restart!");
            Game.Instance.TriggerLevelChange(-1, levelIndex);
            return;
        }
        
        // Check Valid
        if (isFirst)
        {
            if(iconTilemap.GetTile(cellPosition) == tilesMap_Func[1])
            {
                isFirst = false;
                iconTilemap.ClearAllTiles();
            }
            else
            {
                Debug.Log("Invalid click!");
                return;
            }
        }else
        {
            if (baseTilemap.GetTile(cellPosition) == tilesMap_Func[0])
            {
                Debug.Log("Invalid click!");
                return;
            }
        }
        if (step > 0)
        {
            StartCoroutine(DoAction(cellPosition, step, step - 1));
            step--;
            Game.Instance.TriggerLevelChange(step, levelIndex);
        }
        else
        {
            Debug.Log("No more steps!");
            isLose = true;
            Game.Instance.TriggerLevelEnd(false);
        }

        Debug.Log("Level " + worldPoint + "suc clicked!");
    }

    // Start is called before the first frame update
    void Start()
    {
        step = stepMax;
        curTargetNum = 0;
        isWin = false;
        _WinListener = true;
        isLose = false;
        isFirst = true;
        Game.Instance.TriggerLevelChange(step, levelIndex);
        if (lockerTilemap != null)
        {
            lockerTilemap.gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (_WinListener && isWin)
        {
            Game.Instance.TriggerLevelEnd(true);
            _WinListener = false; // Avoid repeatedly trigger
        }
    }
    IEnumerator DoAction(Vector3Int position, int grade, int index)
    { 
        _positionTemp = position;
        for (int i = 1; i < grade + 2; i++)
        {
            if (baseTilemap.GetTile(position) == tilesMap_Func[0])
            {
                baseTilemap.SetTile(position, tilesMap_Common[index]);
            }
            Vector3Int newPosition;
            if (i != grade + 1)
            {
                for (int x = 0; x < i + 1; x++)
                {
                    int y = i - x;
                    newPosition = new Vector3Int(position.x + x, position.y + y, position.z);
                    _TryEdgeReach(newPosition, index);
                    newPosition = new Vector3Int(position.x - x, position.y - y, position.z);
                    _TryEdgeReach(newPosition, index);
                    newPosition = new Vector3Int(position.x + x, position.y - y, position.z);
                    _TryEdgeReach(newPosition, index);
                    newPosition = new Vector3Int(position.x - x, position.y + y, position.z);
                    _TryEdgeReach(newPosition, index);
                }
            }
            yield return new WaitForSeconds(0.1f);
            if (i > 1)
            {
                int j = i - 1;
                for (int x = 0; x < j + 1; x++)
                {
                    int y = j - x;
                    newPosition = new Vector3Int(position.x + x, position.y + y, position.z);
                    _TryReach(newPosition, index);
                    newPosition = new Vector3Int(position.x - x, position.y - y, position.z);
                    _TryReach(newPosition, index);
                    newPosition = new Vector3Int(position.x + x, position.y - y, position.z);
                    _TryReach(newPosition, index);
                    newPosition = new Vector3Int(position.x - x, position.y + y, position.z);
                    _TryReach(newPosition, index);
                }
            }
        }
    }
    void _TryReach(Vector3Int position, int index)
    {
        //Debug.Log("Try reach " + position);
        if (baseTilemap.GetTile(position) == tilesMap_Edge[index])
        {
            baseTilemap.SetTile(position, tilesMap_Common[index]);
        }
    }
    void _TryEdgeReach(Vector3Int position, int index)
    {
        //Debug.Log("Try reach " + position);
        //Valid check
        // int deltaX = position.x - _positionTemp.x;
        // int deltaY = position.y - _positionTemp.y;
        // if (deltaX > 0) deltaX = 1;
        // if (deltaX < 0) deltaX = -1;
        // if (deltaY > 0) deltaY = 1;
        // if (deltaY < 0) deltaY = -1;
        // Vector3Int target = new Vector3Int(position.x - deltaX, position.y - deltaY, 0);
        // Debug.Log("Try valid check " + position + " with " + target + " from " + _positionTemp);
        // if (baseTilemap.GetTile(target) == null )
        // {
        //     return;
        // }

        //Valid check
        if (
        (baseTilemap.GetTile(position + Vector3Int.up) == null 
        || baseTilemap.GetTile(position + Vector3Int.up) == tilesMap_Func[0])
        &&
        (baseTilemap.GetTile(position + Vector3Int.down) == null 
        || baseTilemap.GetTile(position + Vector3Int.down) == tilesMap_Func[0])
        && 
        (baseTilemap.GetTile(position + Vector3Int.right) == null 
        || baseTilemap.GetTile(position + Vector3Int.right) == tilesMap_Func[0])
        && 
        (baseTilemap.GetTile(position + Vector3Int.left) == null 
        || baseTilemap.GetTile(position + Vector3Int.left) == tilesMap_Func[0])
        )
        return;

        if (baseTilemap.GetTile(position) == tilesMap_Func[0]
        || (lockerTilemap != null && lockerTilemap.gameObject.activeSelf == true && lockerTilemap.GetTile(position) == tilesMap_Func[4]))
        {
            baseTilemap.SetTile(position, tilesMap_Edge[index]);
        }
        if (frameAndTargetTilemap.GetTile(position) == tilesMap_Func[2])
        {
            frameAndTargetTilemap.SetTile(position, null);
            curTargetNum++;
            if (curTargetNum >= targetNum)
            {
                isWin = true;
            }
        }
        if (lockerTilemap != null)
        {
            if (frameAndTargetTilemap.GetTile(position) == tilesMap_Func[3])
            {
                lockerTilemap.gameObject.SetActive(true);
            }
        }
    }
}
