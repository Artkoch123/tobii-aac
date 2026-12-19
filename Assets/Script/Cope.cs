using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cope : MonoBehaviour
{
    public List<GameObject> CopeCard = new List<GameObject>();


   public void Addlist(GameObject lol)
    {
        CopeCard.Add(lol);
    }
    public void Removecard(GameObject lol)
    {
        CopeCard.Remove(lol);
    }

   /* public void GiveCard(GameObject lol)
    {

    }*/
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
