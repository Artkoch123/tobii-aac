using System.Collections;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
//using Tobii.Gaming;



//[RequireComponent(typeof(GazeAware))]
public class Admin_script : MonoBehaviour
{
    
    public class CopyCard 
    {
        List<GameObject> CpCard = new List<GameObject>();
    }
    
    private int tick;
    private bool click = false;

    private GameObject activecard;
    public Vector3 s;
    public Transform Canvasparent;
    public GameObject parent;
    public Transform cope_transform;
    public GameObject prefabCategory;
    public GameObject history;

    public int flag_history = 0;


    public static List<string> NAME = new List<string>();
    public static List<int>  ID = new List<int>();
    public static List<string> URL = new List<string>();
    public List<GameObject> Category = new List<GameObject>();
    public static List<int> Number_category = new List<int>();
    public static List<GameObject> ButtonCategory = new List<GameObject>();

    public  List<GameObject> CopyCardd = new List<GameObject>();

   
    private GameObject newObject1;
    public GameObject transform_object1;

    private int count = 0;
    private int step = 0;

    Cope admin = new Cope();


    void TransformObject(GameObject lol)
    {
         
            GameObject Copy_card = Instantiate(lol);
            Copy_card.transform.SetParent(cope_transform, false);
            Copy_card.tag = "Card_transform";
            CopyCardd.Add(Copy_card);
            admin.Addlist(Copy_card);
            SpinOnGaze.cd = true;
            SpinOnGaze.click = false;
            

    }

    public void CardToCategory(GameObject lol, int cardcat)
    {
        
        if (Number_category.Contains(cardcat))
        {
            foreach(GameObject cat in Category)
            {
                if(cat.name == cardcat.ToString())
                {
                    lol.transform.SetParent(cat.transform.Find("Cat1"), false);                      
                }

            }
        }
        
       else
        {
           CreateCategory(lol, cardcat);
        }
        
    }
    void CreateCategory(GameObject lol, int cardcat)
    {
            GameObject newCat = Instantiate(prefabCategory);
            newCat.transform.SetParent(Canvasparent, false);
            newCat.name = cardcat.ToString();
            Category.Add(newCat);
            Number_category.Add(cardcat);
            GameObject Button_Cat = newCat.transform.Find("Number_cat1").gameObject;
            Button_Cat.name = "Number_cat1" + cardcat.ToString();
            if (count < 4)
            {
                Button_Cat.transform.position = Button_Cat.transform.position - s * cardcat;
                ButtonCategory.Add(Button_Cat);
                lol.transform.SetParent(newCat.transform.Find("Cat1"), false);
                count++;
            }
            else
            {
                if (step == 5)
                {
                step = 0;
                }
                Button_Cat.transform.position = Button_Cat.transform.position - s * step;
                Button_Cat.SetActive(false);
                ButtonCategory.Add(Button_Cat);
                lol.transform.SetParent(newCat.transform.Find("Cat1"), false);               
                count++;
                step++;
        }
    }

     public void OffCategory()
    {
        int count = 0;
    
        foreach (GameObject cat in Category)
        {
        
            if (count > 0)
            {
            GameObject Cat = cat.transform.Find("Cat1").gameObject;
            Cat.SetActive(false);
            }
            else
            {
                GameObject Cat = cat.transform.Find("Cat1").gameObject;
                Cat.SetActive(true);
            }
        count++;
        }
        
    }
    
    public void OffAllCategory()
    { 
        foreach (GameObject cat in Category)
        {
                GameObject Cat = cat.transform.Find("Cat1").gameObject;
                Cat.SetActive(false);
        }

    }
   
    public void GiveImageCategory(string cardcat, string url_image)
    {
        foreach (GameObject cat in Category)
        {
            if (cat.name == cardcat)
            {
                Categoty lol = cat.GetComponent<Categoty>();
                lol.category_id = cardcat;
                lol.url_image = url_image;
                lol.Give();
            }
        }   
    }

    

    public void CategoryDeActivate(string name)
    {
        foreach (GameObject obj in ButtonCategory)
        {
            if (obj.name != name)
            {
                obj.GetComponent<CategoryHandle>().CategoryDeActivate();
            }
        }


    }

    public void CategoryActivate(GameObject lol)
    {
        lol.SetActive(true);
    }
   

    void history_setactive_true()
    {
       
        if (flag_history == 1) 
        {
            history.SetActive(false);
            
            OffCategory();
            flag_history = 0; 
             SpinOnGaze.cd = true;
            SpinOnGaze.click = false;

        }
        else
        {
            OffAllCategory();
            history.SetActive(true);
            flag_history = 1;
            SpinOnGaze.cd = true;
            SpinOnGaze.click = false;


        }
    }
    void Add_to_history()
    {
        if (CopyCardd != null)
        { 
            GameObject newCope = Instantiate(parent);
            newCope.transform.SetParent(history.transform.Find("Panel"), false);
            newCope.tag = "InHistoryCope";
            foreach (GameObject cope in CopyCardd)
            {
                Destroy(cope);
            }
            CopyCardd = null;
            SpinOnGaze.cd = true;
            SpinOnGaze.click = false;
        }
    }
    
    void Active_transform_card(GameObject lol)
    {       
            lol.GetComponent<Card_object>().Trash_Active_true();
            activecard = lol;
            SpinOnGaze.cd = true;
            SpinOnGaze.click = false;
        
    }
   
    void AcActive_transform_card2(GameObject lol)
    {
        lol.GetComponent<Card_object>().Trash_Active_true();
        activecard.GetComponent<Card_object>().Trash_Active_false();
        activecard = lol;
        SpinOnGaze.cd = true;
        SpinOnGaze.click = false;
    }

    void Delete_card(GameObject lol)
    {
        //Destroy(lol);
        CopyCardd.Remove(lol);
        admin.Removecard(lol);
        Destroy(activecard);
        SpinOnGaze.cd = true;
        SpinOnGaze.click = false;

    }

    void From_history_to_the_copy(GameObject lol)
    {
        Cope cop = new Cope();
        cop = lol.GetComponent<Cope>();
        foreach (GameObject card in cop.CopeCard)
        {
            //GameObject transformcard = lol.transform.Find(cop.name).gameObject;
            GameObject transformcard = Instantiate(lol.transform.Find(card.name).gameObject);
            transformcard.transform.SetParent(cope_transform, false);
            CopyCardd.Add(transformcard);
        }
        Destroy(lol);
        SpinOnGaze.cd = true;
        SpinOnGaze.click = false;
    }

    void Start()
    {
        // Create_categories_panel();
        // TobiiAPI.Start(settings);
        //_gazeAware = GetComponent<GazeAware>();
        admin = GameObject.Find("Cope").GetComponent<Cope>();
    }

    void Update()
    {
        if (SpinOnGaze.click == true)
        {
            if (SpinOnGaze.Object_data.tag == "Card")
            {
                TransformObject(SpinOnGaze.Object_data);
            }
            if (SpinOnGaze.Object_data.tag == "ButtonCard")
            {
                SpinOnGaze.Object_data.GetComponent<CategoryHandle>().ClickCategory();
            }
            if (SpinOnGaze.Object_data.tag == "Open_history")
            {
                history_setactive_true();
            }
            if (SpinOnGaze.Object_data.tag == "History_card")
            {
                Add_to_history();
            }
            if (SpinOnGaze.Object_data.tag == "Card_transform")
            {
                if (activecard == null)
                {
                    Active_transform_card(SpinOnGaze.Object_data);

                }
                else
                {
                    AcActive_transform_card2(SpinOnGaze.Object_data);
                }
            }
            if (SpinOnGaze.Object_data.tag == "Trash")
            {
                Delete_card(SpinOnGaze.Object_data);
            }
            if (SpinOnGaze.Object_data.tag == "InHistoryCope")
            {
                From_history_to_the_copy(SpinOnGaze.Object_data);
            }

        }
        
    }
   
}