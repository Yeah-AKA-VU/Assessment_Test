using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class SwitchCamera : MonoBehaviour
{
    [Header("Cameras")]
    [Tooltip("List of Cinemachine Virtual Cameras to cycle through.")]
    public List<CinemachineCamera> cameras;

    [Header("Blend Settings")]
    [Tooltip("Blend style used when switching cameras.")]
    public CinemachineBlendDefinition.Styles blendStyle = CinemachineBlendDefinition.Styles.EaseInOut;
    [Tooltip("Duration of the blend in seconds.")]
    public float blendTime = 1f;

    [Header("Input")]
    [Tooltip("Input action for switching cameras (e.g., Space).")]
    public InputActionReference switchAction;

    private int currentIndex = 0;
    private CinemachineBrain brain;

    private void OnEnable()
    {
        if (switchAction != null)
        {
            switchAction.action.Enable();
            switchAction.action.performed += OnSwitchPerformed;
        }
    }

    private void OnDisable()
    {
        if (switchAction != null)
        {
            switchAction.action.performed -= OnSwitchPerformed;
            switchAction.action.Disable();
        }
    }

    private void Start()
    {
        if (cameras == null || cameras.Count == 0)
        {
            Debug.LogWarning("No cameras assigned to SwitchCamera. Please populate the list.");
            return;
        }

        // Find the Cinemachine Brain in the scene
        FindCinemachineBrain();

        // Activate the first camera in the list
        SetActiveCamera(0);
    }

    private void FindCinemachineBrain()
    {
        brain = FindObjectOfType<CinemachineBrain>();
        if (brain == null)
        {
            Debug.LogWarning("No Cinemachine Brain found in the scene. Please add one to your main camera.");
        }
    }

    private void OnSwitchPerformed(InputAction.CallbackContext context)
    {
        if (cameras == null || cameras.Count == 0)
            return;

        int nextIndex = (currentIndex + 1) % cameras.Count;
        SetActiveCamera(nextIndex);
    }

    /// <summary>
    /// Switches to the camera at the specified index in the list.
    /// </summary>
    public void SetActiveCamera(int index)
    {
        if (index < 0 || index >= cameras.Count)
        {
            Debug.LogError($"Invalid camera index: {index}. Must be between 0 and {cameras.Count - 1}.");
            return;
        }

        // Disable all cameras first, then enable the selected one
        for (int i = 0; i < cameras.Count; i++)
        {
            if (cameras[i] != null)
            {
                // In Unity.Cinemachine, we use Enabled instead of Priority
                // Or we can use Priority if available
                cameras[i].Priority = (i == index) ? 10 : 0;
            }
        }

        currentIndex = index;
    }

    // Optional: get the current camera index
    public int GetCurrentCameraIndex()
    {
        return currentIndex;
    }

    // Optional: get the current active camera
    public CinemachineCamera GetCurrentCamera()
    {
        if (cameras != null && currentIndex >= 0 && currentIndex < cameras.Count)
            return cameras[currentIndex];
        return null;
    }
}