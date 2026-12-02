using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEngine.SceneManagement;

[CreateAssetMenu(menuName = "Game/Missions/LoadFinalEndingSceneMissionSO")]
public class LoadFinalEndingSceneMissionSO : MissionSO
{
    protected override void MissionContentPlaying()
    {
        FinalEndingManager.Instance.LoadFinalEndingScene();
    }
}
