#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.Math;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg;
using cfg.AI;
using cfg.common;

namespace CustomGamePlay;

public sealed class LevelModuleDataImpl_DropItem : LevelModuleDataImplBase
{
	private Dictionary<int, AccumulaPer> _normalPer = new Dictionary<int, AccumulaPer>();

	private Dictionary<int, AccumulaPer> _actualPer = new Dictionary<int, AccumulaPer>();

	private Dictionary<int, List<DropItem>> _dropItem = new Dictionary<int, List<DropItem>>();

	private Dictionary<int, int> widgetRange = new Dictionary<int, int>();

	private float DropAngle;

	private float RadiusInterval;

	private float MinRadius;

	private float DropHigh;

	protected override void OnInit()
	{
		base.OnInit();
		AddAllWidgets(GameConfigManager.GetTables(mWorld));
		AddListener();
		Tables tables = mWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		DropAngle = tables.TbGameConst.Get(35200).IntData;
		MinRadius = tables.TbGameConst.Get(35201).FloatData;
		RadiusInterval = tables.TbGameConst.Get(35202).FloatData;
		DropHigh = tables.TbGameConst.Get(35203).FloatData;
	}

	protected override void OnReset()
	{
		RemoveListener();
		_actualPer.Clear();
		_dropItem.Clear();
		base.OnReset();
	}

	private void AddListener()
	{
		mWorld.GetService<IMessageSystem>("MessageService")?.AddListenerCB<EntityDeathBroadData>(1003u, TrySpawnDropItem);
	}

	private void RemoveListener()
	{
		mWorld.GetService<IMessageSystem>("MessageService")?.RemoveListenerCB<EntityDeathBroadData>(1003u, TrySpawnDropItem);
	}

	private void AddDropPlan(int dropDataId)
	{
		if (_normalPer.ContainsKey(dropDataId))
		{
			_actualPer.Remove(dropDataId);
			_actualPer.Add(dropDataId, new AccumulaPer(_normalPer[dropDataId].actualPer, _normalPer[dropDataId].accmulaPer));
		}
		if (!_actualPer.ContainsKey(dropDataId) || _dropItem.ContainsKey(dropDataId))
		{
			return;
		}
		_dropItem.Add(dropDataId, new List<DropItem>());
		DropItemGroupData dropItemGroupData = GameConfigManager.GetTables(mWorld).TbDropItemGroupData.Get(dropDataId);
		if (dropItemGroupData == null)
		{
			return;
		}
		if (dropItemGroupData.DropIDs.Count != dropItemGroupData.Weights.Count)
		{
			Log.Error($"[DropItemGroupData] DropItemGroupData表 ID是{dropDataId} 配置错误，请检查权重相关配置");
			return;
		}
		for (int i = 0; i < dropItemGroupData.DropIDs.Count; i++)
		{
			_dropItem[dropDataId].Add(new DropItem(dropItemGroupData.DropIDs[i], dropItemGroupData.Weights[i]));
		}
	}

	private void AddAllWidgets(Tables tables)
	{
		foreach (KeyValuePair<int, DropItemGroupData> item in tables.TbDropItemGroupData.DataMap)
		{
			int value = item.Value.Weights.Sum();
			widgetRange[item.Key] = value;
			if (!_normalPer.ContainsKey(item.Key))
			{
				_normalPer.Add(item.Key, new AccumulaPer(item.Value.NormalPer, item.Value.KillAddPer));
			}
			AddDropPlan(item.Key);
		}
	}

	private void TrySpawnDropItem(EntityDeathBroadData broadData)
	{
		if (broadData.DeathType == EntityDeathType.SilentRemove || broadData.withoutDrop)
		{
			return;
		}
		uint deadEntityId = broadData.DeadEntityId;
		Entity entity = mWorld.GetEntity(deadEntityId);
		float3? float5 = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		float3? float6 = entity.GetComponent<TransformRotationComponent, Game>().LogicRotation;
		MonsterInfoComponent component = entity.GetComponent<MonsterInfoComponent>();
		int id = component.InstanceInfo.Id;
		int monsterGroupId = component.SpawnInfo.MonsterGroupId;
		MonsterGroupData monsterGroupData = GameConfigManager.GetTables(mWorld).TbMonsterGroupData.Get(monsterGroupId);
		if (monsterGroupData != null)
		{
			int num = monsterGroupData.MonsterID.IndexOf(id);
			if (num != -1 && monsterGroupData.DropItemGroupConfig.Count > num)
			{
				SpawnDropItemByPlanID(mWorld, float5.Value, quaternion.Euler(float6.Value), deadEntityId, monsterGroupData.DropItemGroupConfig[num], bSnap: false, broadData.KillerEntityId);
			}
		}
		EGameMode gameMode = LevelUtils.GetGameMode(mWorld);
		Dictionary<LevelType, List<int>> dictionary = null;
		switch (gameMode)
		{
		case EGameMode.GM_PVE_Tower:
			if (GameConfigManager.GetCurSingleGameConfigData(mWorld).GetPVEStageConfig(EGameMode.GM_PVE_Tower) is PVETowerStageConfig pVETowerStageConfig)
			{
				dictionary = pVETowerStageConfig.CommonMonsterDropConfig;
			}
			break;
		case EGameMode.GM_PVE_LITE:
			if (GameConfigManager.GetCurSingleGameConfigData(mWorld).GetPVEStageConfig(EGameMode.GM_PVE_LITE) is PVEPOIStageConfig pVEPOIStageConfig2)
			{
				dictionary = pVEPOIStageConfig2.CommonMonsterDropConfig;
			}
			break;
		default:
			if (GameConfigManager.GetCurSingleGameConfigData(mWorld).GetPVEStageConfig(EGameMode.GM_PVE_POI) is PVEPOIStageConfig pVEPOIStageConfig)
			{
				dictionary = pVEPOIStageConfig.CommonMonsterDropConfig;
			}
			break;
		}
		if (dictionary != null && dictionary.TryGetValue(component.InstanceInfo.LevelType, out var value))
		{
			SpawnDropItemByPlanID(mWorld, float5.Value, quaternion.Euler(float6.Value), deadEntityId, value, bSnap: false, broadData.KillerEntityId);
		}
	}

	public List<int> SpawnDropItemByPlanID(World world, float3 spawnPosition, quaternion spawnRotation, uint casterId, List<int> planIDList, bool bSnap = true, uint ownerId = 0u)
	{
		List<int> list = new List<int>();
		int index = 0;
		foreach (int planID in planIDList)
		{
			list.AddRange(SpawnDropItemByPlanID(ref index, mWorld, spawnPosition, spawnRotation, casterId, planID, bSnap, ownerId));
		}
		return list;
	}

	public List<int> SpawnDropItemByPlanID(ref int index, World world, float3 spawnPosition, quaternion spawnRotation, uint casterId, int planID, bool bSnap = true, uint ownerId = 0u)
	{
		if (!_actualPer.ContainsKey(planID))
		{
			AddDropPlan(planID);
		}
		List<int> list = new List<int>();
		RandomDropPlan(world, planID, list, ownerId);
		foreach (int item in list)
		{
			DropItemConfig dropItemConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbDropItemConfig.Get(item);
			if (dropItemConfig.DropWay == EDropItemWayEnum.TargetGet)
			{
				DropItemUtils.PickWithoutEntity(world, dropItemConfig.DropType, world.GetEntity(casterId), world.GetEntity(ownerId), dropItemConfig.TypeParamA, dropItemConfig.TypeParamB, dropItemConfig.TypeParamC, null, dropItemConfig.ExtraPickUpParam);
				continue;
			}
			IPhysicsService service = world.GetService<IPhysicsService>(EServiceType.PhysicsService);
			EDropItemWayEnum dropItemWay = EDropItemWayEnum.None;
			int environmentCheckAllFlag = PhysicsLayerDefine.GetEnvironmentCheckAllFlag();
			Vector3 vector = new Quaternion(spawnRotation.x, spawnRotation.y, spawnRotation.z, spawnRotation.w) * Vector3.forward;
			Vector2 normalized = new Vector2(vector.x, vector.z).normalized;
			Vector2 vector2 = CalculateDropPos(normalized, index);
			float3 float5 = spawnPosition;
			float5.x += vector2.x;
			float5.z += vector2.y;
			List<ImpactInfo> impactList = CollectionPool<List<ImpactInfo>, ImpactInfo>.Get();
			if (service.MultiLineCheck(world, float5, float3.down, 10000f, environmentCheckAllFlag, ref impactList))
			{
				float3 float6 = float5;
				float num = float.MaxValue;
				foreach (ImpactInfo item2 in impactList)
				{
					if ((uint)item2.HitEntityId != casterId)
					{
						float num2 = Vector3.Distance(item2.HitLocation.ToVector3(), float5.ToVector3());
						if (num2 < num)
						{
							float6 = item2.HitLocation;
							num = num2;
						}
					}
				}
				float5 = float6;
			}
			else
			{
				dropItemWay = EDropItemWayEnum.PickUpImmediately;
			}
			CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(impactList);
			DropItemUtils.SpawnDropItem(world, spawnPosition, float5, spawnRotation, item, casterId, dropItemWay, ownerId);
			index++;
		}
		if (bSnap)
		{
			ClearDropTypeID(planID);
		}
		return list;
	}

	public void DirectGetDropPlanResult(World world, int planID, List<int> receiverList, bool bSnap = true)
	{
		if (!_actualPer.ContainsKey(planID))
		{
			AddDropPlan(planID);
		}
		RandomDropPlan(world, planID, receiverList, 0u);
		int count = receiverList.Count;
		int num = 0;
		int num2 = 1;
		while (num < count)
		{
			receiverList.Insert(num2, 1);
			num++;
			num2 += 2;
		}
		if (bSnap)
		{
			ClearDropTypeID(planID);
		}
	}

	private void ClearDropTypeID(int planID)
	{
		_actualPer.Remove(planID);
	}

	public void RandomDropPlan(World world, int planID, List<int> dropItems, uint ownerId)
	{
		if (!_actualPer.TryGetValue(planID, out AccumulaPer value))
		{
			return;
		}
		List<int> tagList = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbDropItemGroupData.DataMap[planID].TagList;
		GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		obj.AddTagListToContainer(world, tagList);
		float num = GamePlayStaticUtils.ApplyPropertyModifier(world, EPropertyEnum.DropPlanProbabilityCoe, value.actualPer, ownerId, obj);
		CommonObjectPool.Instance().RecycleToPool(ref obj);
		if (RandomUtil.worldRandomFloat(0f, 1f) - num <= 0f)
		{
			value.actualPer = _normalPer[planID].actualPer;
			int? num2 = RandomDropItem(planID);
			if (num2.HasValue)
			{
				dropItems.Add(num2.Value);
			}
		}
		else
		{
			value.actualPer = System.Math.Min(value.actualPer + value.accmulaPer, 1f);
		}
	}

	private int? RandomDropItem(int planId)
	{
		if (_dropItem.TryGetValue(planId, out List<DropItem> value) && widgetRange.TryGetValue(planId, out var value2))
		{
			int num = RandomUtil.worldRandomInt(1, value2 + 1);
			foreach (DropItem item in value)
			{
				num -= item.Widgets;
				if (num <= 0)
				{
					return item.DropIndex;
				}
			}
			return value[value.Count - 1].DropIndex;
		}
		return null;
	}

	private Vector2 CalculateDropPos(Vector2 direction, int index)
	{
		direction = direction.normalized;
		float num = Mathf.Atan2(direction.y, direction.x);
		int num2 = 0;
		int num3 = 0;
		int i = 4;
		int num4;
		for (num4 = 0; num4 + i <= index; i += 4)
		{
			num4 += i;
			num2++;
		}
		num3 = index - num4;
		float num5 = DropAngle * 0.5f * (MathF.PI / 180f) / ((float)(i / 2) - 0.5f);
		float num6 = ((num3 % 2 != 0) ? ((0f - ((float)(num3 / 2) + 0.5f)) * num5) : (((float)(num3 / 2) + 0.5f) * num5));
		float f = num + num6;
		float num7 = MinRadius + (float)num2 * RadiusInterval;
		float x = num7 * Mathf.Cos(f);
		float y = num7 * Mathf.Sin(f);
		return new Vector2(x, y);
	}
}
