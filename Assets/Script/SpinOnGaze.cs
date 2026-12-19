using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using Tobii.Gaming.Examples.SimpleGazeSelection;
//using static UnityEngine.GraphicsBuffer;
using Tobii.Gaming;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

[RequireComponent(typeof(GazeAware))]
[RequireComponent(typeof(GazePoint))]
public class SpinOnGaze : MonoBehaviour
{
    private GazeAware _gazeAware;
    public GazePoint _point;
    public RaycastHit hit;
    private EventSystem _eventSystem;
    GraphicRaycaster m_Raycaster;
    PointerEventData m_PointerEventData;
    private GameObject old_Object;
    public static GameObject Object_data;
    private int tick;
    private int tick_cd;
    private int count_transform_object = 1;
    public static bool click = false;
    public static bool cd = false;
    void Start()
    {
        _eventSystem = GetComponent<EventSystem>();
        m_Raycaster = GetComponent<GraphicRaycaster>();

    }
    // ������ �� ������, ������ ����������� ���
    public Camera raycastCamera;
    void Update()
    {
        Debug.Log(count_transform_object);
        _point = TobiiAPI.GetGazePoint();
        if (_point.IsRecent())
        {
            m_PointerEventData = new PointerEventData(_eventSystem);
            m_PointerEventData.position = _point.Screen;
            GameObject data = PointerRaycast(m_PointerEventData.position);
            if (data != null)
            {
                if (data.tag != "Untagged")
                {
                    if (cd == false) {
                        if (data != old_Object)
                        {
                            tick = 0;
                            old_Object = data.gameObject;

                        }
                        if (click == false)
                        {
                            tick++;
                        }
                        if (tick >= 50)
                        {
                            Debug.Log("click");
                            Debug.Log("Tag of the object: " + data.tag);
                            Object_data = data.gameObject;
                            click = true;
                            tick = 0;
                        }
                    }
                    if (cd != false) { 
                    
                        tick_cd++;
                        if (tick_cd >= 100)
                        {
                           cd = false;
                           click = false;
                            tick_cd = 0;
                        }
                    }
                }
            }
        }
        GameObject PointerRaycast(Vector2 position)
        {
            PointerEventData pointerData = new PointerEventData(EventSystem.current);
            List<RaycastResult> resultsData = new List<RaycastResult>();
            pointerData.position = position;
            EventSystem.current.RaycastAll(pointerData, resultsData);

            if (resultsData.Count > 0)
            {
                return resultsData[0].gameObject;
            }

            return null;
        }
    }
}