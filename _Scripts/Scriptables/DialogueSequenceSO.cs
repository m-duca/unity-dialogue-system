using UnityEngine;

/// <summary>
/// Store Dialogue Lines
/// </summary> <summary>
[CreateAssetMenu(fileName = "DialogueSequenceSO", menuName = "Scriptables/Dialogues/DialogueSequenceSO")]
public class DialogueSequenceSO : ScriptableObject
{
    // Inspector
    [Header("Dialogues")]
    [SerializeField] private DialogueLine[] _lines;  
    
    // Getters
    public DialogueLine[] Lines { get { return _lines; } }
}
