using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.Modules.BigWorld;

public class EffectUtil
{
	private static int RecursionNum;

	public static EffectOwnerType GetEffectOwnerType(AliveEntity entity, bool isModel = false)
	{
		if (entity == null)
		{
			return EffectOwnerType.None;
		}
		if (isModel && entity.data.entityType != EEntityType.Bullet && entity.data.entityType != EEntityType.Item)
		{
			return EffectOwnerType.None;
		}
		AliveEntity aliveEntity = entity;
		AliveEntity originSummoner = GetOriginSummoner(entity);
		if (originSummoner != null)
		{
			aliveEntity = originSummoner;
		}
		if (aliveEntity is HeroEntity heroEntity)
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (DataUtil.GetUuid2PlayerId(heroEntity.data.UUID) == AzurWorld.playerMgr.myPlayerId || AzurWorld.playerMgr.myPlayerId == 0 || (controllingEntity != null && controllingEntity.entity != null && controllingEntity.entity.data.entityId == heroEntity.data.entityId))
			{
				return EffectOwnerType.SelfHero;
			}
			if (LockUtility.IsEnemy(ECampType.Player, heroEntity.data.campType))
			{
				return EffectOwnerType.Enemy;
			}
			return EffectOwnerType.TeamMate;
		}
		if (aliveEntity is PetEntity petEntity)
		{
			EntityHandle controllingEntity2 = EntityManager.ControllingEntity;
			if (DataUtil.GetUuid2PlayerId(petEntity.data.UUID) == AzurWorld.playerMgr.myPlayerId || AzurWorld.playerMgr.myPlayerId == 0 || (controllingEntity2 != null && controllingEntity2.entity != null && controllingEntity2.entity.data.entityId == petEntity.data.entityId))
			{
				return EffectOwnerType.SelfPet;
			}
			if (LockUtility.IsEnemy(ECampType.Player, petEntity.data.campType))
			{
				return EffectOwnerType.Enemy;
			}
			return EffectOwnerType.TeamMate;
		}
		if (aliveEntity is MonsterEntity monsterEntity)
		{
			if (LockUtility.IsEnemy(ECampType.Player, monsterEntity.data.campType))
			{
				return EffectOwnerType.Enemy;
			}
			return EffectOwnerType.TeamMate;
		}
		if (aliveEntity is ControllableEntity)
		{
			return EffectOwnerType.SelfHero;
		}
		if (aliveEntity is KiBoAIFriendEntity)
		{
			if (aliveEntity.data.campType == KiboDuelDefine.EnemyCamp)
			{
				return EffectOwnerType.Enemy;
			}
			if (aliveEntity.data.campType == KiboDuelDefine.SelfCamp)
			{
				return EffectOwnerType.TeamMate;
			}
			return EffectOwnerType.None;
		}
		if (aliveEntity is KiBoEntity kiBoEntity)
		{
			if (aliveEntity.data.campType == KiboDuelDefine.EnemyCamp)
			{
				return EffectOwnerType.Enemy;
			}
			if (aliveEntity.data.campType == KiboDuelDefine.SelfCamp)
			{
				if (kiBoEntity.data.master?.GetEntity<AliveEntity>() is PlayerEntity playerEntity && playerEntity.data.UUID == AzurWorld.playerMgr.myPlayerId)
				{
					return EffectOwnerType.SelfPet;
				}
				return EffectOwnerType.TeamMate;
			}
			return EffectOwnerType.None;
		}
		if (aliveEntity.data.campType == KiboDuelDefine.EnemyCamp)
		{
			return EffectOwnerType.Enemy;
		}
		if (aliveEntity.data.campType == KiboDuelDefine.SelfCamp)
		{
			return EffectOwnerType.SelfPet;
		}
		return EffectOwnerType.None;
	}

	public static AliveEntity GetOriginSummoner(AliveEntity entity)
	{
		RecursionNum = 0;
		AliveEntity originSummonerInternal = GetOriginSummonerInternal(entity);
		if (originSummonerInternal != entity)
		{
			return originSummonerInternal;
		}
		return null;
	}

	private static AliveEntity GetOriginSummonerInternal(AliveEntity entity)
	{
		if (entity == null)
		{
			return null;
		}
		RecursionNum++;
		if (RecursionNum > 5)
		{
			MJLog.LogError("追溯召唤者层数超过5，停止追溯", ELogModule.BattleRelationGraph);
			return entity;
		}
		if (entity.data.summonProperty.IsSummon())
		{
			AliveEntity aliveEntity = entity.data.owner?.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				return GetOriginSummonerInternal(aliveEntity);
			}
		}
		AliveEntity aliveEntity2 = entity.data.owner?.GetEntity<AliveEntity>();
		if (aliveEntity2 != null)
		{
			return GetOriginSummonerInternal(aliveEntity2);
		}
		return entity;
	}
}
