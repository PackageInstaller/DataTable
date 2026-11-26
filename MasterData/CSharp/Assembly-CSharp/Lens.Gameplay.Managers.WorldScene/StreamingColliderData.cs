using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class StreamingColliderData : ScriptableObject
{
	public int sceneBlockID;

	[SerializeField]
	public List<int> allCollidersIdSet;

	public List<LevelColliderIds> blockLevelColliderIds;

	public List<string> blockLevelNameList;

	public Dictionary<string, LevelColliderIds> level2ColliderIdsMap;

	public void OnBeforeSerialize()
	{
		if (blockLevelColliderIds == null)
		{
			blockLevelColliderIds = new List<LevelColliderIds>();
		}
		if (blockLevelNameList == null)
		{
			blockLevelNameList = new List<string>();
		}
		blockLevelNameList.Clear();
		blockLevelColliderIds.Clear();
		foreach (KeyValuePair<string, LevelColliderIds> item in level2ColliderIdsMap)
		{
			blockLevelNameList.Add(item.Key);
			blockLevelColliderIds.Add(item.Value);
		}
	}

	public void OnAfterDeserialize()
	{
		if (level2ColliderIdsMap == null)
		{
			level2ColliderIdsMap = new Dictionary<string, LevelColliderIds>();
		}
		else
		{
			level2ColliderIdsMap.Clear();
		}
		for (int i = 0; i < blockLevelNameList.Count; i++)
		{
			level2ColliderIdsMap.set_Item(blockLevelNameList.get_Item(i), blockLevelColliderIds.get_Item(i));
		}
	}
}
