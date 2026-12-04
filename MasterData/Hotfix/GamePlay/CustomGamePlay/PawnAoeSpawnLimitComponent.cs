using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class PawnAoeSpawnLimitComponent : BaseComponent
{
	public Dictionary<int, List<uint>> SpawnedAoeDict = new Dictionary<int, List<uint>>();

	public void OnAoeSpawn(World world, uint aoeEntityId)
	{
		AoeModel aoeModelInfoWithEntity = world.GetSingletonComponent<AllAoeDataComponent>().GetAoeModelInfoWithEntity(aoeEntityId);
		if (aoeModelInfoWithEntity.isInit && aoeModelInfoWithEntity.SpawnNumLimit != 0)
		{
			int aoeId = aoeModelInfoWithEntity.AoeId;
			if (!SpawnedAoeDict.TryGetValue(aoeId, out List<uint> value))
			{
				value = CollectionPool<List<uint>, uint>.Get();
				SpawnedAoeDict.Add(aoeId, value);
			}
			value.Add(aoeEntityId);
			while (value.Count > aoeModelInfoWithEntity.SpawnNumLimit)
			{
				uint aoeEntityID = value[0];
				AoeUtils.MarkAoeRemove(world, aoeEntityID);
				value.RemoveAt(0);
			}
		}
	}

	public void OnAoeRemove(World world, uint aoeEntityId)
	{
		AoeModel aoeModelInfoWithEntity = world.GetSingletonComponent<AllAoeDataComponent>().GetAoeModelInfoWithEntity(aoeEntityId);
		if (aoeModelInfoWithEntity.isInit && aoeModelInfoWithEntity.SpawnNumLimit != 0 && SpawnedAoeDict.TryGetValue(aoeModelInfoWithEntity.AoeId, out List<uint> value))
		{
			value.Remove(aoeEntityId);
		}
	}

	public override void OnReset()
	{
		foreach (KeyValuePair<int, List<uint>> item in SpawnedAoeDict)
		{
			item.Deconstruct(out var _, out var value);
			CollectionPool<List<uint>, uint>.Release(value);
		}
		SpawnedAoeDict.Clear();
	}
}
