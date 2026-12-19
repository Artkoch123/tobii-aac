using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Card_object : MonoBehaviour
{
    public string name;
    public string url_image;
    public string category_id;
    public Image im;
    public TMP_Text txt;
    public GameObject Trash;

    //public string category_idString = category_id.ToString();
    public void Show()
    {
        Create_categories_panel();     
    }
    
     void Create_categories_panel()
   { 
        string part_of_the_url = "Assets\\Image";
        string true_url = Path.Combine(part_of_the_url, category_id, url_image);
       Texture2D texture = LoadTextureFromFile(true_url);
        if (texture != null)
        {
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
            im.sprite = sprite;
        }
        //Debug.Log(name);
        txt.text = name.ToString();
    }


    private Texture2D LoadTextureFromFile(string filePath)
    {
        Texture2D texture = null;

        byte[] fileData = System.IO.File.ReadAllBytes(filePath);
        texture = new Texture2D(2, 2);
        if (texture.LoadImage(fileData))
        {
            return texture;
        }

        return null;
    }

    public void Trash_Active_true()
    {
        Trash.SetActive(true);
    }
    public void Trash_Active_false()
    {
        Trash.SetActive(false);
    }
    // Start is called before the first frame update
    void Start()
    {
       // im = GetComponent<Image>();
        //txt = GetComponent<TMPro.TMP_Text>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
