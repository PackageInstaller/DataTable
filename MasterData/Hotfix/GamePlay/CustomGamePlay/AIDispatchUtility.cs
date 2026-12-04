using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

public static class AIDispatchUtility
{
	public static int HandleChooseTeamSpline(World world, Entity playerEntity)
	{
		RoleAvatarInfoComponent component = playerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		int num = 0;
		if (playerEntity.HasTag(1001))
		{
			RoleAvatarInfoComponent component2 = playerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
			if (component2 == null)
			{
				return num;
			}
			playerEntity = world.GetEntity(component2.PlayerEntityId);
		}
		uint teamGroupId = TeamUtils.GetTeamGroupId(world, playerEntity);
		OriginalSceneConfigRecord_AiSpawnPoint originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_AiSpawnPoint>(world, EModuleCfgType.AI);
		if (originalSceneConfig.GroupSplineDic == null || !originalSceneConfig.GroupSplineDic.TryGetValue(teamGroupId, out List<int> value) || value.Count <= 0)
		{
			return teamGroupId switch
			{
				1u => RandomUtil.worldRandomInt(50, 52), 
				2u => RandomUtil.worldRandomInt(60, 62), 
				_ => num, 
			};
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		List<int> list2 = CollectionPool<List<int>, int>.Get();
		List<int> list3 = CollectionPool<List<int>, int>.Get();
		AIDispatchSingletonComponent data = GetData(world);
		AiRoleAttrTableInterface iConfigData = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(world);
		RemoveEntityHoldSpline(world, playerEntity.ID);
		float num2 = 0f;
		foreach (int item2 in value)
		{
			if (originalSceneConfig.SplineConfigDic.TryGetValue(item2, out SceneSplineDataConfig value2))
			{
				num2 = 100f;
				var (num3, num4, num5) = iConfigData.GetLineFactor(component.AiId);
				if (value2._BoolParam)
				{
					num2 *= num3;
				}
				if (data.LineHolderDic.TryGetValue(item2, out List<uint> value3) && value3.Count > value2._maxRoleNum)
				{
					num2 *= num4;
				}
				if (value2._BoolParam2)
				{
					num2 *= num5;
				}
				list.Add(item2);
				list2.Add(Mathf.CeilToInt(num2));
			}
		}
		if (list.Count > 0)
		{
			list3 = new List<int>(list2.Count);
			int num6 = 0;
			foreach (int item3 in list2)
			{
				num6 += item3;
				list3.Add(num6);
			}
			int item = RandomUtil.worldRandomInt(0, num6);
			int num7 = list3.BinarySearch(item);
			if (num7 < 0)
			{
				num7 = ~num7;
			}
			num = list[num7];
		}
		else
		{
			num = value[RandomUtil.worldRandomInt(0, value.Count)];
		}
		RecordEntityHoldSpline(world, playerEntity.ID, num);
		return num;
	}

	public static void RemoveEntityHoldSpline(World world, uint entityId)
	{
		AIDispatchSingletonComponent data = GetData(world);
		if (data.EntityHoldLineDic.TryGetValue(entityId, out var value))
		{
			data.LineHolderDic[value]?.Remove(entityId);
			data.EntityHoldLineDic?.Remove(entityId);
		}
	}

	public static void RecordEntityHoldSpline(World world, uint entityId, int holdSplineIndex)
	{
		AIDispatchSingletonComponent data = GetData(world);
		RemoveEntityHoldSpline(world, entityId);
		data.EntityHoldLineDic[entityId] = holdSplineIndex;
		if (!data.LineHolderDic.TryGetValue(holdSplineIndex, out List<uint> value))
		{
			value = new List<uint>();
			data.LineHolderDic.Add(holdSplineIndex, value);
		}
		value.Add(entityId);
	}

	public static void RegisterSpline(World world, IDispatchSpline dispatchSpline)
	{
		if (GetData(world).DispatchSplines.TryAdd(dispatchSpline.Index, dispatchSpline))
		{
			GetData(world).DispatchSplineNames.TryAdd(dispatchSpline.GetSplineName(), dispatchSpline);
		}
	}

	public static void UnregisterSpline(World world, IDispatchSpline dispatchSpline)
	{
		GetData(world).DispatchSplines.Remove(dispatchSpline.Index);
		GetData(world).DispatchSplineNames.Remove(dispatchSpline.GetSplineName());
	}

	public static IDispatchSpline GetSpline(World world, int dispatchSplineIndex)
	{
		if (GetData(world).DispatchSplines.TryGetValue(dispatchSplineIndex, out IDispatchSpline value))
		{
			return value;
		}
		return null;
	}

	public static bool RequestFire(World world, IDispatchRole role)
	{
		AIDispatchSingletonComponent data = GetData(world);
		if ((role.AssignedBattleRole & EAIBattleRole.FireAuth) == 0)
		{
			return false;
		}
		if ((role.CompleteBattleRole & EAIBattleRole.NoConsumeFireNum) != 0)
		{
			return true;
		}
		if (data.CurrentFireNum >= data.MaxFireNum)
		{
			return false;
		}
		role.AddRole(EAIBattleRole.Firing);
		int currentFireNum = data.CurrentFireNum + 1;
		data.CurrentFireNum = currentFireNum;
		return true;
	}

	public static void ReleaseFire(World world, IDispatchRole role)
	{
		AIDispatchSingletonComponent data = GetData(world);
		if ((role.CompleteBattleRole & EAIBattleRole.NoConsumeFireNum) == 0)
		{
			role.RemoveRole(EAIBattleRole.Firing);
			int currentFireNum = data.CurrentFireNum - 1;
			data.CurrentFireNum = currentFireNum;
		}
	}

	public static uint GetFirstPlayer(World world)
	{
		List<Entity> allPlayerEntity = CollectionPool<List<Entity>, Entity>.Get();
		GamePlayStaticUtils.ServerGetAllPlayerEntity(world, ref allPlayerEntity);
		if (allPlayerEntity.Count <= 0)
		{
			return 0u;
		}
		uint iD = allPlayerEntity[0].ID;
		CollectionPool<List<Entity>, Entity>.Release(allPlayerEntity);
		return iD;
	}

	public static bool ContainsInAnyAbsoluteArea(float3 position, World world, Entity queryMonsterEntity, params uint[] excludeGameObjects)
	{
		EAIBattleRole completeBattleRole = queryMonsterEntity.GetComponent<AIDispatchComponent>().DispatchRole.CompleteBattleRole;
		if ((completeBattleRole & EAIBattleRole.IgnoreAbsoluteArea) != 0)
		{
			return false;
		}
		float playerAbsoluteAreaRadius = GetData(world).GlobalCombatParam.PlayerAbsoluteAreaRadius;
		List<Entity> allPlayerEntity = CollectionPool<List<Entity>, Entity>.Get();
		GamePlayStaticUtils.ServerGetAllPlayerEntity(world, ref allPlayerEntity);
		_ = queryMonsterEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		foreach (Entity item in allPlayerEntity)
		{
			if (item != null && math.distance(item.GetComponent<TransformPositionComponent, Game>().LogicPosition, position) < playerAbsoluteAreaRadius && (completeBattleRole & EAIBattleRole.IgnorePlayerAbsoluteArea) == 0)
			{
				CollectionPool<List<Entity>, Entity>.Release(allPlayerEntity);
				return true;
			}
		}
		CollectionPool<List<Entity>, Entity>.Release(allPlayerEntity);
		foreach (uint item2 in world.GetSingletonComponent<MonsterInstanceComponent>().MonsterSet)
		{
			Entity entity = world.GetEntity(item2);
			uint iD = entity.ID;
			if (!PawnUtil.IsAlive(entity))
			{
				continue;
			}
			bool flag = false;
			for (int i = 0; i < excludeGameObjects.Length; i++)
			{
				if (excludeGameObjects[i] == iD)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			AIDispatchComponent component = entity.GetComponent<AIDispatchComponent>();
			if (component.DispatchConfig != null)
			{
				float3 logicPosition = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
				float num = math.abs(logicPosition.x - position.x);
				float num2 = math.abs(logicPosition.z - position.z);
				float num3 = math.abs(logicPosition.y - position.y);
				float absoluteFieldRadius = component.DispatchConfig.AbsoluteFieldRadius;
				if (num > absoluteFieldRadius || num2 > absoluteFieldRadius || num3 > absoluteFieldRadius)
				{
					continue;
				}
			}
			if (ContainsInAIAbsoluteArea(position, entity))
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsInAIAbsoluteArea(float3 position, Entity entity)
	{
		if (entity == null)
		{
			return false;
		}
		float3 logicPosition = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		float num = logicPosition.x - position.x;
		float num2 = logicPosition.z - position.z;
		float num3 = position.y - logicPosition.y;
		float height = AIViewUtility.GetHeight(entity);
		float num4 = math.sqrt(num * num + num2 * num2);
		float num5 = -0.1f;
		AIDispatchComponent component = entity.GetComponent<AIDispatchComponent>();
		if (component.DispatchConfig != null)
		{
			if (component != null && num4 < component.DispatchConfig.AbsoluteFieldRadius && num3 < height && num3 > num5)
			{
				return true;
			}
		}
		else
		{
			_ = entity.GetComponent<MonsterInstanceIdComponent, Game>().InstanceId;
		}
		return false;
	}

	public static AIDispatchSingletonComponent GetData(World world)
	{
		return world.GetSingletonComponent<AIDispatchSingletonComponent>();
	}

	public static GlobalCombatParam GetGlobalCombatParam(World world)
	{
		return GetData(world).GlobalCombatParam;
	}

	public static bool RegisterRole(World world, IDispatchRole role)
	{
		AIDispatchSingletonComponent data = GetData(world);
		if (data.DispatchRoles.Contains(role))
		{
			return false;
		}
		data.DispatchRoles.Add(role);
		return true;
	}

	public static bool UnregisterRole(World world, IDispatchRole role)
	{
		return GetData(world).DispatchRoles.Remove(role);
	}
}
