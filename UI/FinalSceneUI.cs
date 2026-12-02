using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FinalSceneUI : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI dialogueText;

    [Header("Cinematic Overlay")]
    [SerializeField] private GameObject cinematicOverlay;

    [Header("Dialogue Settings")]
    [SerializeField] private float baseDelay = 1.0f;
    [SerializeField] private float timePerChar = 0.05f;
    [SerializeField] private string dialoguePrefix = "T : ";

    private Queue<DialogueLine> _dialogueQueue = new Queue<DialogueLine>();
    private bool _isProcessingDialogue = false;
    private Coroutine _dialogueRoutine;

    public static FinalSceneUI Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (dialogueText != null) dialogueText.text = string.Empty;
        if (cinematicOverlay != null) cinematicOverlay.SetActive(false);
    }

    public void InjectDialogue(string dialogue, float customDuration = 0f, float customPause = 0f, bool showPrefix = true)
    {
        string finalText = showPrefix ? dialoguePrefix + dialogue : dialogue;
        DialogueLine newLine = new DialogueLine { text = finalText, duration = customDuration, pauseAfterDuration = customPause };
        _dialogueQueue.Enqueue(newLine);

        if (!_isProcessingDialogue) _dialogueRoutine = StartCoroutine(ProcessDialogueQueue());
    }

    public void InjectSequence(DialogueLine[] sequence, float initialDelay = 0f, bool showPrefix = true)
    {
        if (sequence == null || sequence.Length == 0) return;

        foreach (DialogueLine line in sequence)
        {
            DialogueLine modifiedLine = line;
            modifiedLine.text = showPrefix ? dialoguePrefix + line.text : line.text;
            _dialogueQueue.Enqueue(modifiedLine);
        }

        if (!_isProcessingDialogue) _dialogueRoutine = StartCoroutine(ProcessDialogueQueue(initialDelay));
    }

    private IEnumerator ProcessDialogueQueue(float delayBeforeStart = 0f)
    {
        _isProcessingDialogue = true;

        if (delayBeforeStart > 0f) yield return new WaitForSeconds(delayBeforeStart);

        while (_dialogueQueue.Count > 0)
        {
            DialogueLine currentLine = _dialogueQueue.Dequeue();

            float finalDuration = currentLine.duration > 0f
                ? currentLine.duration
                : baseDelay + (currentLine.text.Length * timePerChar);

            if (dialogueText != null) dialogueText.text = currentLine.text;
            yield return new WaitForSeconds(finalDuration);

            if (dialogueText != null) dialogueText.text = string.Empty;
            float totalPause = 0.3f + currentLine.pauseAfterDuration;
            yield return new WaitForSeconds(totalPause);
        }

        if (dialogueText != null) dialogueText.text = string.Empty;
        _isProcessingDialogue = false;
        _dialogueRoutine = null;
    }

    public void ClearDialogues()
    {
        _dialogueQueue.Clear();

        if (_dialogueRoutine != null)
        {
            StopCoroutine(_dialogueRoutine);
            _dialogueRoutine = null;
        }

        _isProcessingDialogue = false;
        if (dialogueText != null) dialogueText.text = string.Empty;
    }

    public void ShowCinematicOverlay()
    {
        if (cinematicOverlay != null) cinematicOverlay.SetActive(true);
    }

    public void HideCinematicOverlay()
    {
        if (cinematicOverlay != null) cinematicOverlay.SetActive(false);
    }

    protected virtual void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
