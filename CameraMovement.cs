using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [HideInInspector]
    public Vector2 moveInput, zoomInput;
    private Transform transfrorm;
    [SerializeField]
    private float speed = 10f, zoomSpeed = 10f, minZoom=1f, maxZoom=10f;
    [SerializeField]
    private WorldSettings worldSettings;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transfrorm = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(new Vector3(moveInput.x * speed * Camera.main.orthographicSize, moveInput.y * speed * Camera.main.orthographicSize, 0) * Time.deltaTime);
        Vector3 position = transform.position;

        position.y = Mathf.Clamp(position.y, 0, worldSettings.worldHeight * GameConstants.yOffset);
        position.x = Mathf.Clamp(position.x, 0, worldSettings.worldWidth * GameConstants.xOffset);

        transform.position = position;

        Camera.main.orthographicSize -= zoomInput.y * zoomSpeed;
        Camera.main.orthographicSize = Mathf.Clamp(Camera.main.orthographicSize, minZoom, maxZoom);
    }
}
