using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Control the dialog UI and flow based on the specified sequence.
/// </summary> <summary>
public class DialogueManager : MonoBehaviour
{
    // Singleton
    public static DialogueManager Instance;

    // Inspector
    [Header("References")]
    [SerializeField] Canvas _dialogueCanvas;
    [SerializeField] TextMeshProUGUI _dialogueText;
    [SerializeField] TextMeshProUGUI _characterNameText;

    [Header("Debug")]
    [SerializeField] DialogueSequenceSO _curSequence;
    [Space]
    public UnityEvent OnLineSkip;
    public UnityEvent OnSequenceEnd;

    // Não serializadas
    private int _curSequenceIndex;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update() => SkipInput();

    private void SkipInput()
    {
        if (_curSequence != null && Input.GetKeyDown(KeyCode.Space)) // Here you can use the New Input System
        {
            // Pass to the next line
            if (_dialogueText.text == _curSequence.Lines[_curSequenceIndex].Text)
            {
                ProgressSequence();
            }
            else // End typing
            {
                StopAllCoroutines();
                _dialogueText.text = _curSequence.Lines[_curSequenceIndex].Text;
            }

            OnLineSkip?.Invoke();
        }
    }

    public void StartSequence(DialogueSequenceSO sequenceValue)
    {
        // Disable player inputs or pause game here
        _curSequence = sequenceValue;
        _curSequenceIndex = 0;
        _dialogueCanvas.enabled = true;

        StartCoroutine(TypeLine_Coroutine());
    }

    private void ProgressSequence()
    {
        if (_curSequenceIndex < _curSequence.Lines.Length - 1) // if isn't the last dialogue line
        {
            _curSequenceIndex++;
            StartCoroutine(TypeLine_Coroutine());
        }
        else // else it's the last dialogue line, end the dialogue sequence
        {
            EndSequence();
        }
    }

    private void EndSequence()
    {
        InputManager.Instance.SetInputMap(InputMapType.Player, true);
        InputManager.Instance.SetInputMap(InputMapType.UI, false);

        _curSequence = null;
        _dialogueCanvas.enabled = false;

        OnSequenceEnd?.Invoke();
    }

    private IEnumerator TypeLine_Coroutine()
    {
        DialogueLine line = _curSequence.Lines[_curSequenceIndex];
        DialogueCharacterSO character = line.Character;

        _dialogueText.text = string.Empty;
        _characterNameText.text = character.CharacterName;
        _characterNameText.color = character.NameColor;

        foreach (char letter in line.Text.ToCharArray())
        {
            _dialogueText.text += letter;
            yield return new WaitForSeconds(character.TypeInterval);
        }
    }
}