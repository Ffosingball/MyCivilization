using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class InputHandler : MonoBehaviour
{
    [SerializeField]
    private GameManager gameManager;
    [SerializeField]
    private CameraMovement cameraMovement;

    public void OnPointerPos(InputValue value)
    {
        gameManager.mousePosition = value.Get<Vector2>();
    }


    void OnFirstInteract(InputValue value)
    { 
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            //Debug.Log("LMB");
            if(gameManager.leftMouseClick!=null)
                gameManager.leftMouseClick(gameManager.objectHoveredByMouse);
        }
    }


    void OnSecondInteract(InputValue value)
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            //Debug.Log("RMB");
            if (gameManager.rightMouseClick != null)
                gameManager.rightMouseClick(gameManager.objectHoveredByMouse);
        }
    }


    public void OnMove(InputValue value)
    {
        cameraMovement.moveInput = value.Get<Vector2>();
    }
    

    public void OnZoom(InputValue value)
    {
        cameraMovement.zoomInput = value.Get<Vector2>();
    }
}
