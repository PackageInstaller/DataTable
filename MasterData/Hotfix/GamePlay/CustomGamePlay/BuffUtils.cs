#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using Entitas;
using UnityEngine.Pool;
using cfg.common;

namespace CustomGamePlay;

public static class BuffUtils
{
	private static BuffBase? SpawnBuff(EBuffTypeEnum buffType, World attachWorld, BuffModel model, in BuffSpawnParam param)
	{
		if (BuffManagerSystem.buffTypeLookup.TryGetValue(buffType, out Type value))
		{
			BuffBase buffBase = (BuffBase)CommonObjectPool.Instance().GetOneObject(value);
			buffBase.Init(attachWorld, model, in param);
			buffBase.OnCreate();
			return buffBase;
		}
		return null;
	}

	public static void AddBuffToEntity(World world, BuffSpawnParam param)
	{
		AddBuffToEntityImpl(world, ref param);
	}

	public static void RemoveBuffFromEntity(World world, int _buffID, Entity _targetEntity)
	{
		if (_targetEntity != null)
		{
			_targetEntity.RemoveBuff(world, _buffID);
		}
	}

	public static void RemoveBuffFromEntityByTag(World world, uint targetEntityId, GamePlayTagContainerCfg tagContainer, EGamePlayTagMatchType matchType)
	{
		if (world.IsRunningClient() && !world.IsStandalone)
		{
			return;
		}
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return;
		}
		BuffComponent component = entity.GetComponent<BuffComponent, Game>();
		for (int i = 0; i < component.AppendBuffData.buffInstanceList.Count; i++)
		{
			BuffBase buffBase = component.AppendBuffData.buffInstanceList[i];
			if (buffBase != null && buffBase.buffModel.GetGamePlayTagContainer().HasTagByMatchType(world, tagContainer, matchType))
			{
				RemoveBuffFromEntity(world, buffBase.buffModel.BuffId, entity);
			}
		}
	}

	public static void AddRemoveBuffInfoToBattleKeyInfos(World world, Entity _targetEntity, ref BuffRemoveNetInfo removeBuffInfo)
	{
		if (_targetEntity != null)
		{
			BattleBuffRemoveNetNotifyKeyMsg oneObject = CommonObjectPool.Instance().GetOneObject<BattleBuffRemoveNetNotifyKeyMsg>();
			oneObject.BuffRemoveNetInfo = removeBuffInfo;
			BattleKeyInfoUtils.AddBattleKeyInfoNotify(world, oneObject);
		}
	}

	public static void RebuildBuffByForceRepInfo(World world, VersionList<FBuffForceRepInfo> buffForceRepInfoList)
	{
		IMatcher matcher = Matcher.AllOf(ComponentIndex<Game, BuffComponent>.value);
		Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(matcher);
		for (int i = 0; i < entities.Length; i++)
		{
			foreach (BuffBase buffInstance in entities[i].GetComponent<BuffComponent, Game>().AppendBuffData.buffInstanceList)
			{
				buffInstance.bIsValidAfterRebuild = false;
			}
		}
		foreach (FBuffForceRepInfo buffForceRepInfo in buffForceRepInfoList)
		{
			RebuildSingleBuffByForceRepInfo(world, buffForceRepInfo);
		}
		List<int> list = CSnap.Core.CollectionPool<List<int>, int>.Get();
		for (int j = 0; j < entities.Length; j++)
		{
			list.Clear();
			Entity entity = entities[j];
			foreach (BuffBase buffInstance2 in entity.GetComponent<BuffComponent, Game>().AppendBuffData.buffInstanceList)
			{
				if (!buffInstance2.bIsValidAfterRebuild)
				{
					list.Add(buffInstance2.buffID);
				}
			}
			foreach (int item in list)
			{
				RemoveBuff_Client(entity, world, item);
			}
		}
		CSnap.Core.CollectionPool<List<int>, int>.Release(list);
	}

	private static void RebuildSingleBuffByForceRepInfo(World world, FBuffForceRepInfo buffForceRepInfo)
	{
		Entity entity = world.GetEntity(buffForceRepInfo.carrierEntityId);
		if (entity == null)
		{
			return;
		}
		BuffModel buffModelById = GetBuffModelById(world, buffForceRepInfo.BuffID);
		BuffComponent component = entity.GetComponent<BuffComponent, Game>();
		if (component == null)
		{
			return;
		}
		BuffBase buffById = entity.GetBuffById(buffForceRepInfo.BuffID);
		if (buffById != null)
		{
			buffById.OverrideInfoBySkillForceRepInfo(buffForceRepInfo);
			buffById.bIsValidAfterRebuild = true;
			return;
		}
		BuffSpawnParam param = new BuffSpawnParam(buffModelById.BuffId, buffForceRepInfo.carrierEntityId, buffForceRepInfo.casterEntityId, buffForceRepInfo.stack, buffForceRepInfo.ShowPassiveSkillID, buffForceRepInfo.BDSource, buffForceRepInfo.RankFactorThousand);
		BuffBase buffBase = SpawnBuff((EBuffTypeEnum)buffModelById.LogicID, world, buffModelById, in param);
		if (buffBase != null)
		{
			buffBase.OverrideInfoBySkillForceRepInfo(buffForceRepInfo);
			component.AppendBuffData.buffInstanceDict.Add(buffForceRepInfo.BuffID, buffBase);
			component.AppendBuffData.buffInstanceList.Add(buffBase);
			buffBase.ClientReconnected(in buffForceRepInfo);
			buffBase.bIsValidAfterRebuild = true;
		}
	}

	public static BuffBase? GetBuffById(World world, uint entityId, int buffId)
	{
		return world.GetEntity(entityId)?.GetBuffById(buffId);
	}

	private static void AddBuffToEntityImpl(World world, ref BuffSpawnParam spawnParam)
	{
		if (spawnParam.RankFactorThousand == 0)
		{
			Log.Error($"[AddBuffToEntityImpl][exception] RankFactorThousand is 0, id is {spawnParam.BuffID}");
		}
		Entity entity = world.GetEntity(spawnParam.TargetEntityID);
		Entity entity2 = world.GetEntity(spawnParam.CasterEntityID);
		if (entity == null)
		{
			return;
		}
		BuffModel buffModelById = GetBuffModelById(world, spawnParam.BuffID);
		BuffBase buffById = entity.GetBuffById(spawnParam.BuffID);
		if (entity2 != null)
		{
			spawnParam.AddStack = (int)GamePlayStaticUtils.ApplyPropertyModifier(world, EPropertyEnum.CasterPassiveSkillStackCoe, spawnParam.AddStack, entity2.ID, buffModelById.GetGamePlayTagContainer());
		}
		BuffBase buffBase = null;
		if (buffById != null)
		{
			if (buffModelById.BuffAddProxy != 0 && buffModelById.BuffAddProxy == 1)
			{
				buffById.duration = buffModelById.StackDuration;
			}
			int addStack = spawnParam.AddStack;
			int stack = buffById.stack;
			int num = buffById.stack + addStack;
			if (num >= buffById.buffModel.MaxStack)
			{
				addStack = buffById.buffModel.MaxStack - buffById.stack;
			}
			else
			{
				addStack = ((num <= 0) ? (-buffById.stack) : addStack);
			}
			buffById.stack += addStack;
			buffById.bIsPermanent = buffModelById.bIsPermanent;
			buffBase = buffById;
			buffById.casterEntityID = spawnParam.CasterEntityID;
			buffById.OverrideRankFactor(spawnParam.RankFactorThousand);
			if (addStack > 0)
			{
				buffBase.OnOverLap(stack, buffById.stack);
				Enumerable.Contains(PassiveDataAnalysis.WhiteList, buffModelById.BuffId);
			}
		}
		else
		{
			buffBase = SpawnBuff((EBuffTypeEnum)buffModelById.LogicID, world, buffModelById, in spawnParam);
			if (buffBase == null)
			{
				Log.Error("[Buff]不含有BuffClass,LogicID：" + buffModelById.LogicID);
				return;
			}
			entity.GetComponent<BuffComponent, Game>().AppendBuffData.buffInstanceDict.Add(buffModelById.BuffId, buffBase);
			entity.GetComponent<BuffComponent, Game>().AppendBuffData.buffInstanceList.Add(buffBase);
			_ = entity2?.ID;
			Enumerable.Contains(PassiveDataAnalysis.WhiteList, buffModelById.BuffId);
			buffBase.Execute();
		}
	}

	private static void RemoveBuff(this Entity entity, World world, int _buffID)
	{
		if (world.IsRunningDedicatedServer())
		{
			RemoveBuff_Server(entity, world, _buffID);
		}
		else if (world.IsRunningClient())
		{
			RemoveBuff_Client(entity, world, _buffID);
		}
	}

	private static void RemoveBuff_Server(Entity entity, World world, int _buffID)
	{
		BuffComponent component = entity.GetComponent<BuffComponent, Game>();
		Dictionary<int, BuffBase> buffInstanceDict = component.AppendBuffData.buffInstanceDict;
		List<BuffBase> buffInstanceList = component.AppendBuffData.buffInstanceList;
		if (buffInstanceDict.TryGetValue(_buffID, out var value))
		{
			if (value.carrierEntity != null)
			{
				BuffRemoveNetInfo removeBuffInfo = new BuffRemoveNetInfo
				{
					BuffId = _buffID,
					TargetEntity = value.carrierEntity.ID
				};
				AddRemoveBuffInfoToBattleKeyInfos(world, entity, ref removeBuffInfo);
			}
			buffInstanceDict.Remove(_buffID);
			buffInstanceList.Remove(value);
			value.OnRemove();
			CommonObjectPool.Instance().RecycleToPool(ref value);
		}
	}

	private static void RemoveBuff_Client(Entity entity, World world, int _buffID)
	{
		Dictionary<int, BuffBase> buffInstanceDict = entity.GetComponent<BuffComponent>().AppendBuffData.buffInstanceDict;
		if (buffInstanceDict.TryGetValue(_buffID, out var value))
		{
			entity.GetComponent<BuffComponent>().AppendBuffData.buffInstanceList.Remove(value);
			buffInstanceDict.Remove(_buffID);
			value.OnRemove();
			CommonObjectPool.Instance().RecycleToPool(ref value);
		}
	}

	public static BuffBase GetBuffById(this Entity entity, int id)
	{
		if (entity == null || entity.GetComponent<BuffComponent, Game>() == null)
		{
			return null;
		}
		if (!entity.GetComponent<BuffComponent, Game>().AppendBuffData.buffInstanceDict.TryGetValue(id, out BuffBase value))
		{
			return null;
		}
		return value;
	}

	public static List<BuffBase> AllocBuffList()
	{
		return UnityEngine.Pool.CollectionPool<List<BuffBase>, BuffBase>.Get();
	}

	public static void RecycleBuffList(List<BuffBase> buffList)
	{
		buffList.Clear();
		UnityEngine.Pool.CollectionPool<List<BuffBase>, BuffBase>.Release(buffList);
	}

	public static BuffModel GetBuffModelById(World world, int _buffId)
	{
		if (!GameConfigManager.TryAddBuffModle(world, _buffId, out var buffModel))
		{
			Log.Error("[BuffUtils] GetBuffModelById failed. buffid: " + _buffId);
		}
		return buffModel;
	}
}
