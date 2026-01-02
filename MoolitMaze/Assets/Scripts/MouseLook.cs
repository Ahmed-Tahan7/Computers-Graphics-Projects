using UnityEngine;

public class MouseLook : MonoBehaviour
{
    // This default value (1000) is now only a placeholder. 
    // It will be overwritten by the saved setting when the game starts.
    public float mouseSensitivity = 400f;

    float xRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // --- NEW CODE STARTS HERE ---
        // Load the "MouseSens" key we saved in the Main Menu.
        // If no save exists (first time playing), default to 400 (or whatever you prefer).
        mouseSensitivity = PlayerPrefs.GetFloat("MouseSens", 400f);
        // --- NEW CODE ENDS HERE ---
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // This rotates the player body (the parent object)
        if (transform.parent != null)
        {
            transform.parent.Rotate(Vector3.up * mouseX);
        }
    }
}