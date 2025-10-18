using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.InputSystem;

public class TeleportationActivator : MonoBehaviour

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    public XRRayInteractor teleportInteractor;
    public InputActionProperty teleportActivation;
    void Start()
    {
            teleportInteractor.gameObject.SetActive(false);
            teleportActivation.action.started += Action_performed  ;
    }

    private void Action_performed(InputAction.CallbackContext obj)
    {
        teleportInteractor.gameObject.SetActive(true);
    }
    // Update is called once per frame
    void Update()
    {
        if (teleportActivation.action.WasReleasedThisFrame())
        {
            teleportInteractor.gameObject.SetActive(false);
        }
    }
}
