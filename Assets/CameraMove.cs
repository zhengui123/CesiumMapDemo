using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public GameObject target;
    public Transform cameraTransform;

    //开局目标角度
    public Vector3 targetRotation = new Vector3(0, 0, 0); 
    public Vector3 targetLocation= new Vector3(0, 0, 0); 

    [SerializeField] private float rotateSpeed = 0.2f;
    [SerializeField] private float zoomSpeed = 0.01f;
    private float lastPinchDistance = -1f;

    public Vector2 lastMousePosition;
    public Vector2 deltaMousePosition;

    public bool isRot = false;
    void Start()
    {
        if (cameraTransform == null && transform.childCount > 0)
        cameraTransform = transform.GetChild(0);
        targetRotation = transform.localEulerAngles;
        targetLocation = cameraTransform.localPosition;
        DebugTxt();
    }


    void Update()
    {
        if(Application.platform == RuntimePlatform.Android && Input.touchCount == 1)
        {
            isRot = true;
        }
        else if(Application.platform == RuntimePlatform.WindowsEditor)
        {
            isRot = true;
        }
        if(isRot)
        {
            if(Input.GetMouseButtonDown(0))
        {
            lastMousePosition = Input.mousePosition;
        }
        if(Input.GetMouseButton(0))
        {
            Vector2 currentMousePosition = Input.mousePosition;
            deltaMousePosition = currentMousePosition - lastMousePosition;
            if(Mathf.Abs(deltaMousePosition.x) <= 0.5f)
            {
                deltaMousePosition.x = 0;
            }
            if(Mathf.Abs(deltaMousePosition.y) <= 0.5f)
            {
                deltaMousePosition.y = 0;
            }
            
            if(targetRotation == Vector3.zero)
            {
                targetRotation = transform.localEulerAngles;
            }
            
            targetRotation += new Vector3(-deltaMousePosition.y, deltaMousePosition.x, 0) * rotateSpeed;
            lastMousePosition = currentMousePosition;
        }
        }
        
       
        if(Input.touchCount >= 2)
        {
            Vector2 touch0Position = Input.GetTouch(0).position;
            Vector2 touch1Position = Input.GetTouch(1).position;
            float distance = Vector2.Distance(touch0Position, touch1Position);

            if(lastPinchDistance == 0)
            {
                lastPinchDistance = distance;
                return ;
            }
            else
            {
                float deltaDistance = distance - lastPinchDistance;

                
                lastPinchDistance = distance;
            }
            Debug.Log("Distance: " + distance);
            targetLocation = cameraTransform.localPosition;

            targetLocation.z = Mathf.Clamp(targetLocation.z + distance * zoomSpeed, -20f, -2f);;
            lastPinchDistance = distance;

        }

         //旋转赋值
        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(targetRotation), Time.deltaTime * 10);
        cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, targetLocation, Time.deltaTime * 10);

    }

    public void DebugTxt()
    {
        Debug.Log("DebugTxt");
    }
}
