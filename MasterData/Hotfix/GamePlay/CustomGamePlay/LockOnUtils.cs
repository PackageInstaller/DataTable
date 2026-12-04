#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg;

namespace CustomGamePlay;

public static class LockOnUtils
{
	public static LockOnData? AddLockOn(World world, uint entityId, int lockOnId, BDSource BDSource, int rankFactorThousand)
	{
		Entity entity = world.GetEntity(entityId);
		if (entity == null)
		{
			return null;
		}
		LockOnComponent component = entity.GetComponent<LockOnComponent>();
		if (component == null)
		{
			Log.Error($"[LockOnUtils][AddLockOn] failed, entity {entityId} has no LockOnComponent");
			return null;
		}
		foreach (LockOnData lockOnData2 in component.LockOnDataList)
		{
			if (lockOnData2.LockOnId == lockOnId)
			{
				if (lockOnData2.IsMarkRemove)
				{
					Log.Error($"[LockOnUtils][AddLockOn][exception] failed, lockOnId {lockOnId} on entity {entityId} is marked for removal");
					return null;
				}
				return lockOnData2;
			}
		}
		LockOnData lockOnData = SpawnLockOnData(world, lockOnId, BDSource, rankFactorThousand);
		if (lockOnData == null)
		{
			Log.Error("[LockOnUtils][AddLockOn] failed, can not get LockOnData from pool");
			return null;
		}
		component.LockOnDataList.Add(lockOnData);
		return lockOnData;
	}

	public static void RemoveLockOn(World world, uint entityId, int lockOnId)
	{
		Entity entity = world.GetEntity(entityId);
		if (entity == null)
		{
			return;
		}
		LockOnComponent component = entity.GetComponent<LockOnComponent>();
		if (component == null)
		{
			Log.Error($"[LockOnUtils][RemoveLockOn] failed, entity {entityId} has no LockOnComponent");
			return;
		}
		for (int i = 0; i < component.LockOnDataList.Count; i++)
		{
			if (component.LockOnDataList[i].LockOnId == lockOnId)
			{
				component.LockOnDataList[i].IsMarkRemove = true;
				break;
			}
		}
	}

	private static LockOnData SpawnLockOnData(World world, int lockOnId, BDSource BDSource, int rankFactorThousand)
	{
		if (!world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbLockOnConfig.DataMap.TryGetValue(lockOnId, out var value))
		{
			Log.Error($"[LockOnUtils][SpawnLockOnData] failed, can not find LockOnConfig for id {lockOnId}");
			return null;
		}
		if (!world.GetSingletonComponent<LockOnPrototypeComponent>().LockOnPrototypeDict.TryGetValue((ELockOnExecuteType)value.LockOnType, out ILockOnBase value2))
		{
			Log.Error($"[LockOnUtils][SpawnLockOnData] failed, can not find LockOnPrototype for type {(ELockOnExecuteType)value.LockOnType}");
			return null;
		}
		LockOnContext lockOnContext = value2.GetLockOnContext();
		LockOnData oneObject = CommonObjectPool.Instance().GetOneObject<LockOnData>();
		oneObject.LockOnId = lockOnId;
		oneObject.LockOnConfig = value;
		oneObject.Context = lockOnContext;
		oneObject.BDSource = BDSource;
		oneObject.RankFactor = new RankFactor(rankFactorThousand);
		return oneObject;
	}

	public static void RebuildLockOnByForceRepInfo(World world, VersionList<FLockOnForceRepInfo> lockOnForceRepInfos)
	{
		IMatcher matcher = Matcher.AllOf(ComponentIndex<Game, LockOnComponent>.value);
		Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(matcher);
		for (int i = 0; i < entities.Length; i++)
		{
			foreach (LockOnData lockOnData in entities[i].GetComponent<LockOnComponent, Game>().LockOnDataList)
			{
				lockOnData.IsValidAfterRebuild = false;
			}
		}
		foreach (FLockOnForceRepInfo lockOnForceRepInfo in lockOnForceRepInfos)
		{
			RebuildSingleLockOnByForceRepInfo(world, lockOnForceRepInfo);
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		for (int j = 0; j < entities.Length; j++)
		{
			list.Clear();
			Entity entity = entities[j];
			LockOnComponent component = entity.GetComponent<LockOnComponent, Game>();
			foreach (LockOnData lockOnData2 in component.LockOnDataList)
			{
				if (!lockOnData2.IsValidAfterRebuild)
				{
					list.Add(lockOnData2.LockOnId);
				}
			}
			foreach (int item in list)
			{
				RemoveSingleLockOnInForceRep(world, entity, component, item);
			}
		}
		CollectionPool<List<int>, int>.Release(list);
	}

	private static void RemoveSingleLockOnInForceRep(World world, Entity entity, LockOnComponent lockOnComponent, int lockOnId)
	{
		for (int i = 0; i < lockOnComponent.LockOnDataList.Count; i++)
		{
			if (lockOnComponent.LockOnDataList[i].LockOnId == lockOnId)
			{
				LockOnData obj = lockOnComponent.LockOnDataList[i];
				lockOnComponent.LockOnDataList.RemoveAt(i);
				Dictionary<ELockOnExecuteType, ILockOnBase> lockOnPrototypeDict = world.GetSingletonComponent<LockOnPrototypeComponent>().LockOnPrototypeDict;
				int lockOnType = obj.LockOnConfig.LockOnType;
				if (lockOnPrototypeDict.TryGetValue((ELockOnExecuteType)lockOnType, out ILockOnBase value))
				{
					value.OnRemove(world, entity, obj);
				}
				CommonObjectPool.Instance().RecycleToPool(ref obj);
				break;
			}
		}
	}

	private static void RebuildSingleLockOnByForceRepInfo(World world, FLockOnForceRepInfo lockOnForceRepInfo)
	{
		Entity entity = world.GetEntity(lockOnForceRepInfo.OwnerEntityId);
		Tables tables = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		if (entity == null || tables.TbLockOnConfig.Get(lockOnForceRepInfo.LockOnId) == null)
		{
			return;
		}
		LockOnComponent component = entity.GetComponent<LockOnComponent, Game>();
		if (component == null)
		{
			return;
		}
		LockOnData lockOnData = null;
		foreach (LockOnData lockOnData2 in component.LockOnDataList)
		{
			if (lockOnData2.LockOnId == lockOnForceRepInfo.LockOnId)
			{
				lockOnData = lockOnData2;
				break;
			}
		}
		if (lockOnData != null)
		{
			lockOnData.IsValidAfterRebuild = true;
			lockOnData.RefreshDataByForceRepInfo(ref lockOnForceRepInfo);
			return;
		}
		lockOnData = AddLockOn(world, lockOnForceRepInfo.OwnerEntityId, lockOnForceRepInfo.LockOnId, lockOnForceRepInfo.BDSource, lockOnForceRepInfo.RankFactorThousand);
		if (lockOnData != null)
		{
			lockOnData.IsValidAfterRebuild = true;
		}
	}

	public static void OnOwnerDead(World world, Entity ownerEntity)
	{
		if (ownerEntity == null)
		{
			return;
		}
		LockOnComponent component = ownerEntity.GetComponent<LockOnComponent>();
		if (component == null)
		{
			return;
		}
		foreach (LockOnData lockOnData in component.LockOnDataList)
		{
			lockOnData.OnOwnerDead(world, ownerEntity);
		}
	}

	public static void OnOwnerRespawn(World world, Entity ownerEntity)
	{
		if (ownerEntity == null)
		{
			return;
		}
		LockOnComponent component = ownerEntity.GetComponent<LockOnComponent>();
		if (component == null)
		{
			return;
		}
		foreach (LockOnData lockOnData in component.LockOnDataList)
		{
			lockOnData.OnOwnerRespawn(world, ownerEntity);
		}
	}
}
