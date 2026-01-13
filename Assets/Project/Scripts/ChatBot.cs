using LLMUnity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatBot : MonoBehaviour
{
    [SerializeField] private LLMCharacter _llmCharacter;
    [SerializeField] private TMP_Text _textView;
    [SerializeField] private Button _sendButton;
    [SerializeField] private TMP_InputField _inputField;

    private void Start()
    {
        _sendButton.onClick.AddListener(async () =>
        {
            _textView.text = "";
            
            string message = _inputField.text;
            string response = await _llmCharacter.Chat(message, OnCallback);
            Debug.Log(response);
        });
    }

    private void OnCallback(string message)
    {
        _textView.text = message;
    }
}