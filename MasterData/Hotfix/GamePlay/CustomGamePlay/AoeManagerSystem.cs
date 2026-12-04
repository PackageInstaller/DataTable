#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class AoeManagerSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem
{
	public AoeManagerSystem(IMatcher matcher)
		: base((IMatcher)Matcher.AllOfTags(1005))
	{
	}

	public AoeManagerSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(1005);
	}

	public void Initialize()
	{
		AoeBehaviorLibrary.InitAoeBehaviorLibrary();
	}

	public override void Execute()
	{
		base.Execute();
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		World world = GetWorld();
		if (world.IsRunningDedicatedServer())
		{
			if (AOEDataAnalysis._AoeDataAnalysis == null)
			{
				AOEDataAnalysis._AoeDataAnalysis = new AOEDataAnalysis();
			}
			AOEDataAnalysis._AoeDataAnalysis.ResetFrameCount(world);
		}
		HandleDelayCreateAoeInfo(world);
		AllAoeDataComponent singletonComponent = world.GetSingletonComponent<AllAoeDataComponent>();
		for (int num = entities.Length - 1; num >= 0; num--)
		{
			Entity entity = entities[num];
			uint iD = entity.ID;
			AoeDataInfo aoeDataInfoWithEntity = singletonComponent.GetAoeDataInfoWithEntity(iD);
			singletonComponent.GetAoeModelInfoWithEntity(iD);
			HandleAoeSingleEntity(entity, world);
			HandleAoeNetCompData(entity, world);
			if (aoeDataInfoWithEntity.bIsNeedForceRemove)
			{
				HandleAoeOnRemove(entity);
			}
		}
	}

	private void HandleAoeSingleEntity(Entity aoeEntity, World world)
	{
		uint iD = aoeEntity.ID;
		float currentFrameCommandFrameInterval = world.CurrentFrameCommandFrameInterval;
		AllAoeDataComponent singletonComponent = world.GetSingletonComponent<AllAoeDataComponent>();
		AoeDataInfo aoeDataInfoWithEntity = singletonComponent.GetAoeDataInfoWithEntity(iD);
		AoeModel aoeModelInfoWithEntity = singletonComponent.GetAoeModelInfoWithEntity(iD);
		HandleAoeOnCreate(aoeEntity, world);
		aoeDataInfoWithEntity.TimePassed += currentFrameCommandFrameInterval;
		aoeDataInfoWithEntity.Duration -= currentFrameCommandFrameInterval;
		aoeDataInfoWithEntity.LastFramePosition = aoeDataInfoWithEntity.Position;
		for (int i = 0; i < aoeModelInfoWithEntity.AoeOnTweenFuncList.Count; i++)
		{
			if (aoeModelInfoWithEntity.AoeOnTweenFuncList[i] != null)
			{
				float3 float5 = aoeModelInfoWithEntity.AoeOnTweenFuncList[i].OnTween();
				if (math.length(float5) >= 0.0001f)
				{
					aoeDataInfoWithEntity.Position += float5 * aoeModelInfoWithEntity.MoveSpeed * world.CurrentFrameCommandFrameInterval;
				}
			}
		}
		aoeDataInfoWithEntity.EntityEnterRange.Clear();
		aoeDataInfoWithEntity.EntityExitRange.Clear();
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		for (int j = 0; j < aoeDataInfoWithEntity.EntityInRange.Count; j++)
		{
			list.Add(aoeDataInfoWithEntity.EntityInRange[j]);
		}
		List<uint> list2 = AoeCheckRange(world, iD, aoeModelInfoWithEntity, aoeDataInfoWithEntity);
		for (int k = 0; k < list2.Count; k++)
		{
			uint item = list2[k];
			if (!list.Contains(item))
			{
				aoeDataInfoWithEntity.EntityEnterRange.Add(item);
			}
		}
		for (int l = 0; l < list.Count; l++)
		{
			uint item2 = list[l];
			if (!list2.Contains(item2))
			{
				aoeDataInfoWithEntity.EntityExitRange.Add(item2);
			}
		}
		if (aoeDataInfoWithEntity.EntityEnterRange.Count > 0 && aoeModelInfoWithEntity.AoeBehaviorDic.ContainsKey(EAoeBehaviorType.AoeOnEntityEnter) && aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnEntityEnter] != null)
		{
			for (int m = 0; m < aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnEntityEnter].Count; m++)
			{
				aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnEntityEnter][m]?.DoExecute(EAoeBehaviorType.AoeOnEntityEnter);
			}
		}
		if (aoeDataInfoWithEntity.EntityExitRange.Count > 0 && aoeModelInfoWithEntity.AoeBehaviorDic.ContainsKey(EAoeBehaviorType.AoeOnEntityExit) && aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnEntityExit] != null)
		{
			for (int n = 0; n < aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnEntityExit].Count; n++)
			{
				aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnEntityExit][n]?.DoExecute(EAoeBehaviorType.AoeOnEntityExit);
			}
		}
		if (aoeModelInfoWithEntity.TickTime > 0f && aoeModelInfoWithEntity.AoeBehaviorDic.ContainsKey(EAoeBehaviorType.AoeOnTick) && aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnTick] != null && aoeDataInfoWithEntity.TimePassed >= (float)(aoeDataInfoWithEntity.TickTimes + 1) * aoeModelInfoWithEntity.TickTime)
		{
			if (aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnTick] != null)
			{
				for (int num = 0; num < aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnTick].Count; num++)
				{
					if (aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnTick][num] != null)
					{
						aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnTick][num].DoExecute(EAoeBehaviorType.AoeOnTick);
					}
				}
			}
			aoeDataInfoWithEntity.TickTimes++;
		}
		if (aoeModelInfoWithEntity.AoeBehaviorDic.ContainsKey(EAoeBehaviorType.AoeOnUpdate) && aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnUpdate] != null)
		{
			for (int num2 = 0; num2 < aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnUpdate].Count; num2++)
			{
				aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnUpdate][num2]?.DoExecute(EAoeBehaviorType.AoeOnUpdate);
			}
		}
		foreach (KeyValuePair<EAoeBehaviorType, List<AoeBenchMarkBehavior>> item3 in aoeModelInfoWithEntity.AoeBehaviorDic)
		{
			for (int num3 = 0; num3 < item3.Value.Count; num3++)
			{
				item3.Value[num3].Update();
			}
		}
		if (aoeModelInfoWithEntity.bIsDestroyWithCaster)
		{
			Entity entity = world.GetEntity(aoeDataInfoWithEntity.CasterId);
			if (entity == null || entity.HasTag(17))
			{
				MarkAoeRemove(iD, aoeDataInfoWithEntity);
			}
		}
		if (aoeModelInfoWithEntity.bIsDestroyWithOwner)
		{
			Entity entity2 = world.GetEntity(aoeDataInfoWithEntity.OwnerId);
			if (entity2 == null || entity2.HasTag(17))
			{
				MarkAoeRemove(iD, aoeDataInfoWithEntity);
			}
		}
		if (aoeDataInfoWithEntity.TimePassed >= aoeModelInfoWithEntity.LifeTime)
		{
			MarkAoeRemove(iD, aoeDataInfoWithEntity);
		}
		if (aoeDataInfoWithEntity.TimeDelayDestroy > 0f)
		{
			aoeDataInfoWithEntity.TimeDelayDestroy -= currentFrameCommandFrameInterval;
			if (aoeDataInfoWithEntity.TimeDelayDestroy <= 0f)
			{
				MarkAoeRemove(iD, aoeDataInfoWithEntity);
			}
		}
		CollectionPool<List<uint>, uint>.Release(list);
	}

	private void MarkAoeRemove(uint aoeEntityID, AoeDataInfo dynData)
	{
		dynData.bIsNeedForceRemove = true;
	}

	private List<uint> AoeCheckRange(World world, uint aoe, AoeModel modelData, AoeDataInfo dynData)
	{
		List<uint> entityInRange = dynData.EntityInRange;
		entityInRange.Clear();
		for (int i = 0; i < modelData.AoeCheckRangeFuncList.Count; i++)
		{
			if (modelData.AoeCheckRangeFuncList[i] == null)
			{
				continue;
			}
			List<uint> curInRangeList = CollectionPool<List<uint>, uint>.Get();
			modelData.AoeCheckRangeFuncList[i].CheckRange(ref curInRangeList);
			for (int j = 0; j < curInRangeList.Count; j++)
			{
				uint item = curInRangeList[j];
				if (!entityInRange.Contains(item))
				{
					entityInRange.Add(item);
				}
			}
			CollectionPool<List<uint>, uint>.Release(curInRangeList);
		}
		dynData.EntityInRange = entityInRange;
		return entityInRange;
	}

	private void HandleAoeNetCompData(Entity aoe, World world)
	{
		AllAoeDataComponent singletonComponent = world.GetSingletonComponent<AllAoeDataComponent>();
		AoeDataInfo aoeDataInfoWithEntity = singletonComponent.GetAoeDataInfoWithEntity(aoe.ID);
		AoeModel aoeModelInfoWithEntity = singletonComponent.GetAoeModelInfoWithEntity(aoe.ID);
		AoeNetDataComponent component = aoe.GetComponent<AoeNetDataComponent, Game>();
		component.Position = aoeDataInfoWithEntity.Position;
		component.ForwardVector = aoeDataInfoWithEntity.ForwardVector;
		component.Radius = aoeModelInfoWithEntity.Radius;
		component.LastFramePosition = aoeDataInfoWithEntity.LastFramePosition;
		if (aoeModelInfoWithEntity.bIsNeedSyncInRangeList)
		{
			component.InRangeEntityId.Clear();
			for (int i = 0; i < aoeDataInfoWithEntity.EntityInRange.Count; i++)
			{
				_ = aoeDataInfoWithEntity.EntityInRange[i];
				component.InRangeEntityId.Add(aoeDataInfoWithEntity.EntityInRange[i]);
			}
			for (int j = 0; j < aoeDataInfoWithEntity.EntityInFrameGetDamage.Count; j++)
			{
				if (!component.InRangeEntityId.Contains(aoeDataInfoWithEntity.EntityInFrameGetDamage[j]))
				{
					component.InRangeEntityId.Add(aoeDataInfoWithEntity.EntityInFrameGetDamage[j]);
				}
			}
		}
		aoeDataInfoWithEntity.EntityInFrameGetDamage.Clear();
	}

	private void HandleAoeOnCreate(Entity aoeEntity, World world)
	{
		uint iD = aoeEntity.ID;
		AllAoeDataComponent singletonComponent = world.GetSingletonComponent<AllAoeDataComponent>();
		AoeDataInfo aoeDataInfoWithEntity = singletonComponent.GetAoeDataInfoWithEntity(iD);
		AoeModel aoeModelInfoWithEntity = singletonComponent.GetAoeModelInfoWithEntity(iD);
		AoeNetDataComponent component = aoeEntity.GetComponent<AoeNetDataComponent, Game>();
		if (!aoeDataInfoWithEntity.bIsNewCreate)
		{
			return;
		}
		aoeDataInfoWithEntity.bIsNewCreate = false;
		List<uint> list = AoeCheckRange(world, iD, aoeModelInfoWithEntity, aoeDataInfoWithEntity);
		if (aoeModelInfoWithEntity.AoeBehaviorDic.ContainsKey(EAoeBehaviorType.AoeOnCreate) && aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnCreate] != null)
		{
			for (int i = 0; i < aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnCreate].Count; i++)
			{
				aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnCreate][i]?.DoExecute(EAoeBehaviorType.AoeOnCreate);
			}
		}
		GameAoeEvent oneObject = CommonObjectPool.Instance().GetOneObject<GameAoeEvent>();
		oneObject.AoeConfigId = aoeModelInfoWithEntity.AoeId;
		GameStatisEventUtil.AddEvent(world, oneObject);
		if (aoeModelInfoWithEntity.bIsNeedSyncCreateInRangeList)
		{
			component.CreateRangeEntityId.Clear();
			foreach (uint item in list)
			{
				component.CreateRangeEntityId.Add(item);
			}
		}
		aoeDataInfoWithEntity.EntityInRange.Clear();
		AoeCreateNotifyOwner(iD, aoeDataInfoWithEntity.OwnerId);
	}

	private void HandleAoeOnRemove(Entity aoeEntity)
	{
		World world = GetWorld();
		uint iD = aoeEntity.ID;
		AllAoeDataComponent singletonComponent = world.GetSingletonComponent<AllAoeDataComponent>();
		AoeDataInfo aoeDataInfoWithEntity = singletonComponent.GetAoeDataInfoWithEntity(iD);
		AoeModel aoeModelInfoWithEntity = singletonComponent.GetAoeModelInfoWithEntity(iD);
		if (!aoeDataInfoWithEntity.bIsNeedForceRemove)
		{
			return;
		}
		if (aoeModelInfoWithEntity.AoeBehaviorDic.ContainsKey(EAoeBehaviorType.AoeOnRemove) && aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnRemove] != null)
		{
			for (int i = 0; i < aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnRemove].Count; i++)
			{
				aoeModelInfoWithEntity.AoeBehaviorDic[EAoeBehaviorType.AoeOnRemove][i]?.DoExecute(EAoeBehaviorType.AoeOnRemove);
			}
		}
		AoeRemoveNotifyOwner(iD, aoeDataInfoWithEntity.OwnerId);
		singletonComponent.RemoveAoeDataInfoWithEntity(iD);
		singletonComponent.RemoveAoeModelInfoWithEntity(iD);
		world.DestroyEntity(aoeEntity);
	}

	private void HandleDelayCreateAoeInfo(World world)
	{
		float currentFrameCommandFrameInterval = world.CurrentFrameCommandFrameInterval;
		for (int num = AoeUtils.DelaySpawnAoeHandles.Count - 1; num >= 0; num--)
		{
			FDelaySpawnAoeHandle value = AoeUtils.DelaySpawnAoeHandles[num];
			value.DelayTimeHandle -= currentFrameCommandFrameInterval;
			if (value.DelayTimeHandle <= 0.0001f)
			{
				AoeUtils.DelaySpawnAoeHandles.RemoveAt(num);
				EntitySpawnUtil.SpawnAoeEntity(world, value.AoeFromParams);
			}
			else
			{
				AoeUtils.DelaySpawnAoeHandles[num] = value;
			}
		}
	}

	private void AoeCreateNotifyOwner(uint AoeEntityId, uint OwnerId)
	{
		World world = GetWorld();
		Entity entity = world.GetEntity(OwnerId);
		if (entity != null)
		{
			PawnAoeSpawnLimitComponent component = entity.GetComponent<PawnAoeSpawnLimitComponent>();
			if (component == null)
			{
				Log.Error($"[AoeManagerSystem] PawnAoeSpawnLimitComponent not found for entity {OwnerId}, aoe {AoeEntityId}");
			}
			else
			{
				component.OnAoeSpawn(world, AoeEntityId);
			}
		}
	}

	private void AoeRemoveNotifyOwner(uint AoeEntityId, uint OwnerId)
	{
		World world = GetWorld();
		Entity entity = world.GetEntity(OwnerId);
		if (entity != null)
		{
			PawnAoeSpawnLimitComponent component = entity.GetComponent<PawnAoeSpawnLimitComponent>();
			if (component == null)
			{
				Log.Error($"[AoeManagerSystem] PawnAoeSpawnLimitComponent not found for entity {OwnerId}, aoe {AoeEntityId}");
			}
			else
			{
				component.OnAoeRemove(world, AoeEntityId);
			}
		}
	}
}
