#define LOG_WARNING
using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class AllDetectedEnemyDataComponent : BaseComponent
{
	public Dictionary<uint, DetectedEnemyDataInfo> AllDetectedEnemyEntityDatas = new Dictionary<uint, DetectedEnemyDataInfo>();

	public List<uint> AllDetectedEnemyEntity = new List<uint>();

	public void AddDetectedEnemyDataInfoWithEntity(uint EntityID, DetectedEnemyDataInfo dataInfo)
	{
		if (dataInfo != null)
		{
			Log.Warning($"[DetectedEnemyManagerSystem] {EntityID} Add to list. Duration{dataInfo.Duration}");
		}
		if (AllDetectedEnemyEntityDatas.TryGetValue(EntityID, out DetectedEnemyDataInfo value))
		{
			CommonObjectPool.Instance().RecycleToPool(ref value);
			AllDetectedEnemyEntityDatas[EntityID] = dataInfo;
		}
		else
		{
			AllDetectedEnemyEntity.Add(EntityID);
			AllDetectedEnemyEntityDatas.Add(EntityID, dataInfo);
		}
	}

	public DetectedEnemyDataInfo GetDetectedEnemyDataInfoWithEntity(uint EntityID)
	{
		if (AllDetectedEnemyEntityDatas.ContainsKey(EntityID))
		{
			return AllDetectedEnemyEntityDatas[EntityID];
		}
		return null;
	}

	public void RemoveDetectedEnemyDataInfoWithEntity(uint EntityID)
	{
		if (AllDetectedEnemyEntityDatas.TryGetValue(EntityID, out DetectedEnemyDataInfo value))
		{
			AllDetectedEnemyEntity.Remove(EntityID);
			AllDetectedEnemyEntityDatas.Remove(EntityID);
			CommonObjectPool.Instance().RecycleToPool(ref value);
		}
	}

	public override void OnReset()
	{
		AllDetectedEnemyEntityDatas?.Clear();
		AllDetectedEnemyEntity?.Clear();
	}
}
