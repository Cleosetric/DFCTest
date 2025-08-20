using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilman
{
    public enum CollectibleType
    {
        Score,
        AddLife,
        ReduceLife,
    }

    [CreateAssetMenu(menuName = "Game/Collectible Data", fileName = "NewCollectibleData")]
    public class CollectibleData : ScriptableObject
    {
        public CollectibleType type;
        public int value = 1;
    }
}
