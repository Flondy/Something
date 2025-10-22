using UnityEngine;
using System.Collections;

public class gameBehav : MonoBehaviour
{

    public GameObject lvlCAM;
    public GameObject playerCAM;

    public GameObject LVL1;
    public GameObject LVL2;
    public GameObject LVL3;
    public GameObject LVL4;



    // Use this for initialization
    void Start()
    {
        ArrayList LVLS = new ArrayList();
        LVLS.Add(LVL1);
        LVLS.Add(LVL2);
        LVLS.Add(LVL3);
        LVLS.Add(LVL4); ;
        GameObject currentLVL =
        checkCurrentLVL(LVLS);
        if(currentLVL == null)
        {
            Debug.Log("CURRENTLEVEL 0 ???");
        }
        else
        {

            Debug.Log("Level" + currentLVL.name + " beginnt");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (lvlCAM.GetComponent<Camera>().enabled == false && playerCAM.GetComponent<Camera>().enabled == false)
        {
            Debug.Log("Spiel beginnt");
            playerCAM.GetComponent<Camera>().enabled = true;
        }
    }


    public GameObject checkCurrentLVL(ArrayList LVLS)
    {
        GameObject curLEV = new GameObject();
        curLEV.name = "NULL";
        foreach (GameObject o in LVLS)
        {
            if (o.activeSelf == true)
            {

                curLEV = o;
            }
        }
        if(curLEV.name == "NULL")
        {
            return null;
        }
        return curLEV;
    }
}
