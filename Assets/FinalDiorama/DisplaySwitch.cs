using Unity.VisualScripting;
using UnityEngine;

public class DisplaySwitch : MonoBehaviour
{
    [SerializeField] Camera camera1;
    [SerializeField] Camera camera2;
    [SerializeField] Camera camera3;
    [SerializeField] Camera camera4;
    [SerializeField] Camera camera5;
    [SerializeField] Camera camera6;
    [SerializeField] Camera camera7;
    [SerializeField] Camera camera8;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SwitchCamera(1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SwitchCamera(2);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SwitchCamera(3);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            SwitchCamera(4);
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            SwitchCamera(5);
        }
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            SwitchCamera(6);
        }
        if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            SwitchCamera(7);
        }
        if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            SwitchCamera(8);
        }
    }

    public void SwitchCamera(int cameraNumber)
    {
        switch (cameraNumber)
        {
            case 1:
                camera1.enabled = true;
                camera2.enabled = false;
                camera3.enabled = false;
                camera4.enabled = false;
                camera5.enabled = false;
                camera6.enabled = false;
                camera7.enabled = false;
                camera8.enabled = false;
                break;
            case 2:
                camera1.enabled = false;
                camera2.enabled = true;
                camera3.enabled = false;
                camera4.enabled = false;
                camera5.enabled = false;
                camera6.enabled = false;
                camera7.enabled = false;
                camera8.enabled = false;
                break;
            case 3:
                camera1.enabled = false;
                camera2.enabled = false;
                camera3.enabled = true;
                camera4.enabled = false;
                camera5.enabled = false;
                camera6.enabled = false;
                camera7.enabled = false;
                camera8.enabled = false;
                break;
            case 4:
                camera1.enabled = false;
                camera2.enabled = false;
                camera3.enabled = false;
                camera4.enabled = true;
                camera5.enabled = false;
                camera6.enabled = false;
                camera7.enabled = false;
                camera8.enabled = false;
                break;
            case 5:
                camera1.enabled = false;
                camera2.enabled = false;
                camera3.enabled = false;
                camera4.enabled = false;
                camera5.enabled = true;
                camera6.enabled = false;
                camera7.enabled = false;
                camera8.enabled = false;
                break;
            case 6:
                camera1.enabled = false;
                camera2.enabled = false;
                camera3.enabled = false;
                camera4.enabled = false;
                camera5.enabled = false;
                camera6.enabled = true;
                camera7.enabled = false;
                camera8.enabled = false;
                break;
            case 7:
                camera1.enabled = false;
                camera2.enabled = false;
                camera3.enabled = false;
                camera4.enabled = false;
                camera5.enabled = false;
                camera6.enabled = false;
                camera7.enabled = true;
                camera8.enabled = false;
                break;
            case 8:
                camera1.enabled = false;
                camera2.enabled = false;
                camera3.enabled = false;
                camera4.enabled = false;
                camera5.enabled = false;
                camera6.enabled = false;
                camera7.enabled = false;
                camera8.enabled = true;
                break;
        }
    }
}
