using Azur.Core.Collection;
using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class EntityUtility
{
	public static void GetElementCatchResult(this EntityHandle entityHandle, ref bool isBounce, ref bool isIgnore)
	{
		isBounce = false;
		isIgnore = false;
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		foreach (BaseElement existElement in entity.data.elementProperty.existElements)
		{
			if (existElement.free || existElement.config == null)
			{
				continue;
			}
			if (existElement.types.Contains(204))
			{
				isBounce = true;
				break;
			}
			if (existElement is ImmuneElement immuneElement)
			{
				if (immuneElement.immuneType == TImmuneElementParams.EElementImmuneType.ElementType && immuneElement.immuneElementTypes.Contains(1))
				{
					isBounce = true;
					break;
				}
				if (immuneElement.immuneType == TImmuneElementParams.EElementImmuneType.Tag && immuneElement.immuneTags.Contains(22))
				{
					isBounce = true;
					break;
				}
			}
			if (existElement.types.Contains(202))
			{
				isIgnore = true;
				break;
			}
			if (existElement is StealthElement)
			{
				isIgnore = true;
				break;
			}
		}
	}

	public static bool IsPlayerCampMainControl(AliveData aliveData)
	{
		if (aliveData == null)
		{
			return true;
		}
		HeroData obj = aliveData as HeroData;
		if (obj != null && obj.IsAIControl)
		{
			return false;
		}
		if (IsHeroNpc(aliveData))
		{
			return false;
		}
		if (aliveData.summonProperty.IsSummon())
		{
			EntityHandle owner = aliveData.owner;
			if (owner != null && owner.GetEntity<HeroEntity>()?.data.IsAIControl == true)
			{
				return false;
			}
		}
		if (KiboDuelAPI.IsInKiBoArena())
		{
			if (aliveData.entityType == EEntityType.WeatherEntity)
			{
				return true;
			}
			return aliveData.campType == KiboDuelDefine.SelfCamp;
		}
		if (!aliveData.isMainControl)
		{
			bool flag = aliveData.summonProperty.IsSummon();
			if (flag)
			{
				bool flag2;
				switch (aliveData.owner?.GetEntity<AliveEntity>()?.data.entityType)
				{
				case EEntityType.Hero:
				case EEntityType.Pet:
				case EEntityType.Mount:
				case EEntityType.Independent:
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			if (flag)
			{
				return false;
			}
			EEntityType entityType = aliveData.entityType;
			if (entityType == EEntityType.Hero || entityType == EEntityType.Mount || entityType == EEntityType.Pet || entityType == EEntityType.Independent)
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsHeroNpc(AliveData aliveData)
	{
		if (!(aliveData is NpcData))
		{
			return false;
		}
		string[] fsmconfig = aliveData.unitConfig.fsmconfig;
		if (fsmconfig == null)
		{
			return false;
		}
		string[] array = fsmconfig;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Contains("PlayerFsm"))
			{
				return true;
			}
		}
		return false;
	}

	public static void KillAliveEntity(this EntityHandle entityHandle, int attackerEntityId)
	{
		AliveElementSystem.InjectElement(705283724, 0, attackerEntityId, entityHandle.entity.data.entityId, AddElementStruct.DEFAULT, new CustomBattleVerifyInfo
		{
			skillVerifyType = SkillVerifyType.SkillVerifyTypeGM,
			opTime = (ulong)TimeUtility.NowMillisecond
		}, null, 0, null, 0, 0uL);
	}

	public static Transform FindChild(Transform root, string name)
	{
		if (root.name == name)
		{
			return root;
		}
		for (int i = 0; i < root.childCount; i++)
		{
			Transform transform = FindChild(root.GetChild(i), name);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	public static bool CheckAffectedEntityType(EEntityType entityType, EEntityTypeFilter affectedType)
	{
		EEntityTypeFilter eEntityTypeFilter = (EEntityTypeFilter)(1L << (int)entityType);
		return (eEntityTypeFilter & affectedType) == eEntityTypeFilter;
	}

	public static bool CheckWhitelistCollisionBehavior(EEntityType entityType)
	{
		if (entityType == EEntityType.PuzzleItem || entityType == EEntityType.DynaTerrain || entityType == EEntityType.VehicleItem || entityType == EEntityType.WorldItem || entityType == EEntityType.MoveVehicleItem)
		{
			return true;
		}
		return false;
	}

	public static bool CheckBlacklistCollisionBehavior(EntityHandle entityHandle)
	{
		Entity entity = entityHandle.entity;
		switch (entity.data.entityType)
		{
		case EEntityType.Hero:
		case EEntityType.KiBoBoss:
		case EEntityType.KiBoAiFriend:
		case EEntityType.Pet:
		case EEntityType.Monster:
		case EEntityType.KiBoMonster:
		case EEntityType.HomePet:
		case EEntityType.KiBo:
		case EEntityType.DefenseTower:
		case EEntityType.BaseTower:
		case EEntityType.ControllableEntity:
		case EEntityType.KiBoNpcEntity:
		case EEntityType.NPC:
			return true;
		default:
			if (entity.data.entityType == EEntityType.WorldItem)
			{
				WorldItemEntity obj = entity as WorldItemEntity;
				if (obj != null && obj.worldData.worldType == EWorldObjectType.KiboEgg)
				{
					return true;
				}
			}
			return false;
		}
	}
}
