using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattleRelationUtil
{
	private static int RecursionNum;

	public static FightSetInfo GetFightSetInfoByEntity(EntityHandle entity)
	{
		RecursionNum = 0;
		return GetFightSetInfoByEntity(entity, ref RecursionNum);
	}

	private static FightSetInfo GetFightSetInfoByEntity(EntityHandle handle, ref int recursionNum)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		if (entity == null || !entity.IsValid())
		{
			return default;
		}
		if (recursionNum >= 5)
		{
			MJLog.LogError("entity查找FightSet递归次数超过5，请检查相关逻辑是否出现死循环", ELogModule.BattleRelationGraph);
			return default;
		}
		recursionNum++;
		FightSetInfo result = default;
		if (entity.data.summonProperty.IsSummon())
		{
			EntityHandle owner = entity.data.owner;
			if (owner != null && owner.IsValid())
			{
				return GetFightSetInfoByEntity(owner, ref recursionNum);
			}
		}
		else if (entity is IndependentEntity || entity is BulletEntity)
		{
			EntityHandle owner2 = entity.data.owner;
			if (owner2 != null && owner2.IsValid())
			{
				return GetFightSetInfoByEntity(owner2, ref recursionNum);
			}
		}
		else if (entity is MonsterEntity monsterEntity)
		{
			result.BattleRelationSetType = EBattleRelationSetType.EnemyGroup;
			if (Macro.IsBattleSimulator || monsterEntity.data.BelongGroup == null)
			{
				result.UUID = monsterEntity.data.UUID;
				result.CampType = ECampType.Monster;
			}
			else
			{
				result = monsterEntity.data.BelongGroup.FightSetInfo;
			}
		}
		else if (entity is PlayerEntity || entity is HeroEntity || entity is MountEntity || entity is PetEntity || entity is ControllableEntity)
		{
			if (!AzurWorld.Instance.IsMulitPlayerOnlineMode)
			{
				result = AzurWorld.playerMgr.myPlayerData.FightSetInfo;
			}
			else
			{
				EntityHandle entityHandle = entity.GetPlayer();
				if (entityHandle == null && (entity.data.entityType == EEntityType.Pet || entity.data.entityType == EEntityType.Mount))
				{
					entityHandle = (entity.data as PetData)?.heroEntity?.GetEntity<AliveEntity>()?.GetPlayer();
				}
				if (entityHandle != null && entityHandle.IsValid())
				{
					PlayerEntity entity2 = entityHandle.GetEntity<PlayerEntity>();
					result.BattleRelationSetType = EBattleRelationSetType.Player;
					result.UUID = entity2.data.UUID;
					result.CampType = ECampType.Player;
					return result;
				}
			}
		}
		if (entity.data.owner != null)
		{
			EntityHandle owner3 = entity.data.owner;
			if (owner3 != null && owner3.IsValid())
			{
				return GetFightSetInfoByEntity(owner3, ref recursionNum);
			}
		}
		return result;
	}

	public static void FindAroundOpposite(Vector3 pos, float radius, float height, ECampType myCamp, ref HashSet<FightSetInfo> res)
	{
		List<EntityHandle> allMonsters = EntityManager.GetAllMonsters();
		foreach (AzurPlayerData value in AzurWorld.playerMgr.playerDataCenter.allPlayerDatas.Values)
		{
			AliveEntity aliveEntity = value.playerEntity?.GetEntity<PlayerEntity>()?.data.controllingEntity?.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.isAlive && LockUtility.IsEnemy(myCamp, value.FightSetInfo.CampType))
			{
				Vector3 vec = aliveEntity.transform.position - pos;
				if (vec.toXZ().sqrMagnitude < radius * radius && Math.Abs(vec.y) < height)
				{
					res.Add(value.FightSetInfo);
				}
			}
		}
		foreach (EntityHandle item in allMonsters)
		{
			MonsterEntity entity = item.GetEntity<MonsterEntity>();
			if (entity != null && entity.isAlive && entity.data.controlProperty.logicActive && entity.data.BelongGroup != null && LockUtility.IsEnemy(myCamp, entity.data.BelongGroup.CampType) && (entity.transform.position - pos).sqrMagnitude < radius * radius)
			{
				res.Add(entity.data.BelongGroup.FightSetInfo);
			}
		}
	}

	public static bool HasAroundOpposite(Vector3 pos, float radius, float height, ECampType myCamp, Predicate<FightSetInfo> exclude)
	{
		List<EntityHandle> allMonsters = EntityManager.GetAllMonsters();
		Dictionary<uint, AzurPlayerData> allPlayerDatas = AzurWorld.playerMgr.playerDataCenter.allPlayerDatas;
		float num = radius * radius;
		foreach (AzurPlayerData value in allPlayerDatas.Values)
		{
			AliveEntity aliveEntity = value.playerEntity?.GetEntity<PlayerEntity>()?.data.controllingEntity?.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.isAlive && LockUtility.IsEnemy(myCamp, value.FightSetInfo.CampType))
			{
				Vector3 vec = aliveEntity.transform.position - pos;
				if (vec.toXZ().sqrMagnitude < num && Math.Abs(vec.y) < height && !exclude(value.FightSetInfo))
				{
					return true;
				}
			}
		}
		foreach (EntityHandle item in allMonsters)
		{
			MonsterEntity entity = item.GetEntity<MonsterEntity>();
			if (entity != null && entity.isAlive && entity.data.controlProperty.logicActive && entity.data.BelongGroup != null && LockUtility.IsEnemy(myCamp, entity.data.BelongGroup.CampType) && (entity.transform.position - pos).sqrMagnitude < num && !exclude(entity.data.BelongGroup.FightSetInfo))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsInBattle(EntityHandle entity)
	{
		if (Macro.IsBattleSimulator)
		{
			if (!BattleManager.IsInFieldBattle())
			{
				return BattleManager.IsInKiBoBattle();
			}
			return true;
		}
		return BattleManager.relationGraph.IsInBattle(entity);
	}

	public static bool IsInMyBusinessBattle(FightSetInfo set)
	{
		return BattleManager.relationGraph.IsInBattle(set, AzurWorld.playerMgr.myPlayerData.FightSetInfo);
	}

	public static bool IsInMyBusinessBattle()
	{
		return BattleManager.relationGraph.IsInBattle(AzurWorld.playerMgr.myPlayerData.FightSetInfo);
	}
}
