using UnityEngine;

/// <summary>
/// Stores the settings of a character that participates in dialogue lines.
/// </summary> <summary>
[CreateAssetMenu(fileName = "DialogueCharacterSO", menuName = "Scriptables/Dialogues/DialogueCharacterSO")]
public class DialogueCharacterSO : ScriptableObject
{
    // Inspector
    [Header("Settings")]
    [SerializeField] private string _characterName;
    [SerializeField] private Color _nameColor = Color.white;
    [SerializeField, Range(0.01f, 0.5f)] private float _typeInterval;

    // Getters
    public string CharacterName { get { return _characterName; } }
    public Color NameColor { get { return _nameColor; } }
    public float TypeInterval { get { return _typeInterval; } }
}
