using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;



public class introductionScript : MonoBehaviour
{

    
    public Transform panel;
    
    public GameObject wholeGame;
    public GameObject intro;
    int pageNumber=1;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
 


    public void nextButtonClick()
    {
        if(pageNumber < 6){
        panel.Find("inPage" + pageNumber)?.gameObject.SetActive(false);
        pageNumber++;
        panel.Find("inPage" + pageNumber)?.gameObject.SetActive(true);}
        else{
            intro.SetActive(false);
            wholeGame.SetActive(true);
        }

    }



    void Update()
    {
        
    }
}
