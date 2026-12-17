using Assets._01.Scripts.Utils;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets._01.Scripts.Level
{
    public class LevelMaker_Test : MonoBehaviour
    {
        [SerializeField] private LevelMaker levelMaker;
        [SerializeField] private StageDataSO stageData;
        [SerializeField] private int startLevel;

        [ContextMenu("MakeLevel")]
        public void MakeLevel()
        {
            CustomLogger.AssertArray("레벨 데이터, 레벨 메이커가 비어있습니다.",stageData != null,levelMaker != null);
            levelMaker.SetStage(stageData, startLevel);
            levelMaker.MakeLevel(startLevel);
        }
    }
}
