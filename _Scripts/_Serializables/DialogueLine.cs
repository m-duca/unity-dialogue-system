using UnityEngine;
using System;

/// <summary>
/// Object that stores text and which character is saying
/// </summary>
[Serializable]
public class DialogueLine
{
    // Inspector
    [Header("Content")]
    [SerializeField, TextArea(2, 10)] private string _text;
    [SerializeField] private DialogueCharacterSO _character;

    // Getters
    public string Text { get { return _text; } }
    public DialogueCharacterSO Character { get { return _character; } }
}
