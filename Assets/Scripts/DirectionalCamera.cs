using UnityEngine;
using System;
using UnityEngine.InputSystem;

public class DirectionalCamera : MonoBehaviour
{
    public float sensitivity = 500f;
    public float minPitch = -60f;
    public float maxPitch = 60f;
    public float minYaw = -60f;
    public float maxYaw = 60f;

    private float yaw;
    private float pitch;

    void LateUpdate()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        yaw += mouseX;
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        yaw = Mathf.Clamp(yaw, minYaw, maxYaw);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}
