using Assets._01.Scripts.Utils;
using System;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets._01.Scripts.Level
{
    public class LevelMaker : MonoBehaviour
    {
        [SerializeField] private Vector2Int mapStartPos;
        [SerializeField] private Tilemap levelTileMap;
        private StageDataSO _curStage;
        private Tilemap _curLevel;
        private int _curLevelNum;

        public void SetStage(StageDataSO stage, int startLevel)
        {
            CustomLogger.Assert(stage != null, "StageData is Null");
            _curStage = stage;
        }

        public void MakeLevel(int levelNum)
        {
            CustomLogger.Assert(
                (levelTileMap != null, "LevelTileMap is Null"),
                (_curStage != null, "Stage is Null"),
                (levelNum >= 0 && levelNum < _curStage.LevelDatas.Length, "StartLevel is not in range"));

            if (!_curStage.TryGetLevel(levelNum, out LevelData level)) return;

            _curLevel = level.levelTile;

            levelTileMap.ClearAllTiles();

            BoundsInt bounds = level.levelTile.cellBounds;
            levelTileMap.SetTilesBlock(bounds,level.levelTile.GetTiles(bounds));

            CustomLogger.Log($"{_curStage} - {_curLevel} Level Maked!");
        }
    }
}