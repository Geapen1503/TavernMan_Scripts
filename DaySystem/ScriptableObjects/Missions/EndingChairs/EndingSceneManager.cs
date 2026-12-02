using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class EndingSceneManager : MonoBehaviour
{
    [System.Serializable]
    public struct CinematicMapping
    {
        public FinalSceneCinematicMissionSO mission;
        public PlayableDirector director;
    }

    public static EndingSceneManager Instance { get; private set; }

    [Header("Cutscenes Sequence")]
    [SerializeField] private List<CinematicMapping> mappings;

    private Coroutine _sequenceRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        StopAllDirectors();
    }

    private void Start()
    {
        StartEndingSequence();
    }

    public void StartEndingSequence()
    {
        if (_sequenceRoutine != null)
        {
            StopCoroutine(_sequenceRoutine);
            _sequenceRoutine = null;
        }

        _sequenceRoutine = StartCoroutine(PlayEndingSequenceRoutine());
    }

    public PlayableDirector GetDirector(FinalSceneCinematicMissionSO mission)
    {
        if (mappings == null || mission == null) return null;

        foreach (CinematicMapping mapping in mappings)
        {
            if (mapping.mission == mission) return mapping.director;
        }

        return null;
    }

    private void StopAllDirectors()
    {
        if (mappings == null) return;

        foreach (CinematicMapping mapping in mappings)
        {
            if (mapping.director != null)
            {
                mapping.director.playOnAwake = false;
                mapping.director.Stop();
            }
        }
    }

    private IEnumerator PlayEndingSequenceRoutine()
    {
        if (mappings == null || mappings.Count == 0) yield break;

        yield return null;

        for (int i = 0; i < mappings.Count; i++)
        {
            CinematicMapping mapping = mappings[i];

            if (mapping.director == null)
            {
                Debug.LogWarning($"[EndingSceneManager] Missing PlayableDirector at index {i}.");
                continue;
            }

            yield return StartCoroutine(PlayCinematicSmooth(mapping));

            if (i < mappings.Count - 1 && mapping.director.state == PlayState.Playing)
            {
                mapping.director.Stop();
            }
        }

        _sequenceRoutine = null;
    }

    private IEnumerator PlayCinematicSmooth(CinematicMapping mapping)
    {
        PlayableDirector director = mapping.director;
        FinalSceneCinematicMissionSO mission = mapping.mission;
        FinalSceneUI finalSceneUI = FinalSceneUI.Instance;

        if (finalSceneUI != null) finalSceneUI.ShowCinematicOverlay();

        yield return null;

        if (finalSceneUI != null && mission != null && mission.dialogueSequence != null && mission.dialogueSequence.Length > 0)
        {
            finalSceneUI.InjectSequence(mission.dialogueSequence, mission.startDelay, mission.showPrefix);
        }

        director.time = 0;
        director.Evaluate();

        yield return null;

        director.Play();

        yield return null;

        if (finalSceneUI != null) finalSceneUI.HideCinematicOverlay();

        float duration = (float)director.duration;
        if (duration > 0f) yield return new WaitForSeconds(duration);

        yield return null;
    }
}
