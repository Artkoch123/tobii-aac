using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;

public class Categoty : MonoBehaviour
{
    public Image im;
    public string category_id;
    public string url_image;

    public void Give()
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
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
