using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
public class ButtonFollowVisual : MonoBehaviour
{
    [Header("Button Movement")]
    public Transform visualTarget;
    public Vector3 localAxis;
    public float resetSpeed = 5f;

    [Header("Button FX")]
    public ParticleSystem buttonParticles;  // ← drag your Particle System prefab here in the Inspector

    private Vector3 initialPosition;
    private Vector3 offset;
    private Transform pokeAttachTransform;
    private XRBaseInteractable interactable;
    private bool isFollowing = false;
    private bool freeze = false;

    void Start()
    {
        initialPosition = visualTarget.localPosition;
        interactable = GetComponent<XRBaseInteractable>();

        // Add event listeners
        interactable.selectEntered.AddListener(Follow);
        interactable.hoverExited.AddListener(Reset);
        interactable.selectEntered.AddListener(FreezeVisual);
    }

    public void Reset(BaseInteractionEventArgs hover)
    {
        isFollowing = false;
        freeze = false;
    }

    public void Follow(BaseInteractionEventArgs hover)
    {
        if (hover.interactorObject is XRPokeInteractor interactor)
        {
            isFollowing = true;
            freeze = false;

            pokeAttachTransform = interactor.attachTransform;
            offset = pokeAttachTransform.position - visualTarget.position;
        }
    }

    public void FreezeVisual(BaseInteractionEventArgs hover)
    {
        if (hover.interactorObject is XRPokeInteractor)
        {
            freeze = true;

            // 🔹 Play particle effect when button is pressed
            if (buttonParticles != null)
            {
                buttonParticles.Play();
            }
        }
    }

    void Update()
    {
        if (freeze) return;

        if (isFollowing && pokeAttachTransform != null)
        {
            Vector3 localTargetPosition = visualTarget.InverseTransformPoint(pokeAttachTransform.position + offset);
            Vector3 constrainedLocalTargetPosition = Vector3.Project(localTargetPosition, localAxis);
            visualTarget.position = visualTarget.TransformPoint(constrainedLocalTargetPosition);
        }
        else
        {
            visualTarget.localPosition = Vector3.Lerp(visualTarget.localPosition, initialPosition, Time.deltaTime * resetSpeed);
        }
    }
}
