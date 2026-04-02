using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Tooltip("The fixed height of one screen in Unity units.")]
    private float screenHeight = 36f;

    [Tooltip("Reference to the player's Transform component.")]
    public Transform player;

    // The Y position the camera's center is currently locked to.
    private float targetCameraY;

    void Start()
    {
        // 1. Initialize the target Y to the player's starting height, 
        //    rounded to the nearest multiple of screenHeight.
        float startY = player.position.y;
        targetCameraY = Mathf.Round(startY / screenHeight) * screenHeight;

        // 2. Set the camera's position immediately.
        transform.position = new Vector3(transform.position.x, targetCameraY, transform.position.z);
    }

    void Update()
    {
        // Only run the logic if the player reference is set.
        if (player == null) return;

        // 1. Calculate the current screen's vertical center based on player's position.
        //    This effectively figures out what screen the player SHOULD be on.
        float playerScreenCenterY = Mathf.Floor((player.position.y + (screenHeight / 2f)) / screenHeight) * screenHeight;

        // 2. Check if the player is moving up or down to a new screen.
        if (targetCameraY != playerScreenCenterY)
        {
            // The player has crossed an upper OR lower boundary!

            // 3. Update the camera's locked position.
            targetCameraY = playerScreenCenterY;

            // 4. INSTANTLY snap the camera to the new Y position.
            transform.position = new Vector3(
                transform.position.x,
                targetCameraY,
                transform.position.z
            );
        }
    }
}
