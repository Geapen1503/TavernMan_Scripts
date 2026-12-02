using UnityEngine;

[CreateAssetMenu(menuName = "Game/Missions/Final Scene Cinematic")]
public class FinalSceneCinematicMissionSO : ScriptableObject
{
    [Header("Configuration")]
    public float startDelay = 0f;
    public bool showPrefix = true;
    public DialogueLine[] dialogueSequence;
}
