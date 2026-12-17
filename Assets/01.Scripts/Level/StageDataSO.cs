using System;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets._01.Scripts.Level
{
    [Serializable]
    public struct LevelData
    {
        public Tilemap levelTile;
        public Vector2 playerSpawnPos;
    }

    [CreateAssetMenu(fileName = "Stage Data", menuName = "KJY/Level/Stage Data")]
    public class StageDataSO : ScriptableObject
    {
        [field: SerializeField] public LevelData[] LevelDatas { get; private set; }

        public bool TryGetLevel(int index, out LevelData level)
        {
            Tilemap levelTile = null;
            level = new();
            
            if (index >= 0 && index < LevelDatas.Length )
            {
                level = LevelDatas[index];
                levelTile = level.levelTile;
            }

            return levelTile != null;
        }
    }
}
