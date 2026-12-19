using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CategoryHandle : MonoBehaviour
{
   public GameObject panelcard;
    Admin_script admin = new Admin_script();
    // Start is called before the first frame update
    void Start()
    {
        admin = GameObject.Find("~Admin").GetComponent<Admin_script>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
        public void ClickCategory()
    {
        admin.CategoryDeActivate(gameObject.name);
        CategoryActivate();
        Debug.Log(gameObject.name);
        SpinOnGaze.click = false;
        SpinOnGaze.cd = true;
    } 

    public void CategoryActivate()
    { 
        panelcard.SetActive(true);
    }
    public void CategoryDeActivate()
    { 
        panelcard.SetActive(false);
    }
}
