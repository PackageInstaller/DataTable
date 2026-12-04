using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class AllObstacleItemDataComponent : BaseComponent
{
	public Dictionary<uint, ObstacleItemDataInfo> AllObstacleItemEntityDatas = new Dictionary<uint, ObstacleItemDataInfo>();

	private int NotEntityObstacleItemIndex;

	public void AddObstacleItemDataInfoWithEntity(uint EntityID, ObstacleItemDataInfo dataInfo)
	{
		if (!AllObstacleItemEntityDatas.ContainsKey(EntityID))
		{
			AllObstacleItemEntityDatas.Add(EntityID, dataInfo);
		}
	}

	public ObstacleItemDataInfo GetObstacleItemDataInfoWithEntity(uint EntityID)
	{
		if (AllObstacleItemEntityDatas.ContainsKey(EntityID))
		{
			return AllObstacleItemEntityDatas[EntityID];
		}
		return null;
	}

	public void RemoveObstacleItemDataInfoWithEntity(uint EntityID)
	{
		if (AllObstacleItemEntityDatas.TryGetValue(EntityID, out ObstacleItemDataInfo value))
		{
			AllObstacleItemEntityDatas.Remove(EntityID);
			CommonObjectPool.Instance().RecycleToPool(ref value);
		}
	}

	public override void OnReset()
	{
		AllObstacleItemEntityDatas?.Clear();
	}
}
