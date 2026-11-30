using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Transform mainCameraTransform;

    void Start()
    {
        mainCameraTransform = Camera.main.transform;
    }

    // LateUpdate ensures the camera has finished moving for the frame
    void LateUpdate()
    {
        transform.LookAt(transform.position + mainCameraTransform.forward);
    }
}