using UnityEngine;

/// <summary>
/// Triggers a sequence of dialogues based on a trigger collision.
/// </summary> <summary>
public class DialogueTrigger : MonoBehaviour
{
    // Inspector
    [Header("Settings")]
    [SerializeField] private bool _hasToInteract;
    [SerializeField] private DialogueTriggerEndType _endType;

    [Header("References")]
    [SerializeField] private DialogueSequenceSO _dialogueSequence;

    // Not serialized
    private bool _canInteract = false;
    private bool _alreadyInteract = false;

    private void Update() => InteractInput();

    private void InteractInput()
    {
        if (!_hasToInteract || _alreadyInteract) return;

        if (_canInteract && Input.GetKeyDown(KeyCode.E)) // Here you can use the New Input System
        {
            SendDialogueSequence();
            _alreadyInteract = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (!_hasToInteract)
            {
                SendDialogueSequence();
                return;
            }

            _canInteract = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!_hasToInteract) return;

        _canInteract = false;
    }

    private void SendDialogueSequence()
    {
        if (DialogueManager.Instance == null)
        {
            Debug.LogError("DialogueManager ref not found!");
            return;
        }

        DialogueManager.Instance.StartSequence(_dialogueSequence);
        DialogueManager.Instance.OnSequenceEnd.AddListener(SetEnd);
    }

    private void SetEnd()
    {
        if (_endType == DialogueTriggerEndType.Destroy)
            Destroy(gameObject);
        else
            _alreadyInteract = false;
    }
}
