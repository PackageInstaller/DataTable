using System;
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class WeaponManagerUtil
{
	public static List<uint> m_addWpEntityIdsCache = new List<uint>();

	public static Entity CreateWeaponEntityToOwner(World world, Entity pawnEntity, uint weaponID, EWeaponChangeSource source, uint strengthenId = 0u)
	{
		Entity entity = CreateWeaponEntity(world, pawnEntity, weaponID, source, strengthenId);
		if (entity == null)
		{
			if (source != EWeaponChangeSource.GM)
			{
				_ = 2;
			}
			return null;
		}
		return entity;
	}

	public static Entity CreateWeaponEntity(World world, Entity pawnEntity, uint weaponId, EWeaponChangeSource source, uint strengthenId)
	{
		if (!(pawnEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor is CombatActorRole combatActorRole))
		{
			return null;
		}
		Entity entity = combatActorRole.CreateInventoryWeapon(world, weaponId);
		combatActorRole.AddNewInventoryWeapon(world, entity.ID);
		if (entity == null)
		{
			return null;
		}
		if (!world.IsRunningDedicatedServer())
		{
			_ = world.IsStandalone;
		}
		return entity;
	}

	public static bool ServerSwitchWeapon(Entity pawnEntity, uint weaponId, World world)
	{
		if (!PawnUtil.IsAlive(pawnEntity))
		{
			return false;
		}
		return SwitchWeaponImpl(pawnEntity, weaponId, world);
	}

	public static bool ClientSwitchWeapon(Entity pawnEntity, uint weaponId, World world)
	{
		if (!PawnUtil.IsAlive(pawnEntity))
		{
			return false;
		}
		if (!PawnCanSwitchWeapon(pawnEntity))
		{
			return false;
		}
		return SwitchWeaponImpl(pawnEntity, weaponId, world);
	}

	public static bool PawnCanSwitchWeapon(Entity pawnEntity)
	{
		return true;
	}

	public static bool SwitchWeaponImpl(Entity pawnEntity, uint weaponId, World world, bool isNeedNotify = true)
	{
		uint weaponEntityID = 0u;
		if (WeaponOperationUtil.HasWeapon(world, pawnEntity, weaponId, ref weaponEntityID))
		{
			return SwitchWeaponEntityImpl(pawnEntity, weaponId, weaponEntityID, world, isNeedNotify);
		}
		return false;
	}

	public static bool SwitchWeaponEntityImpl(Entity pawnEntity, uint weaponId, uint weaponEntityID, World world, bool isNeedNotify = true)
	{
		bool flag = true;
		uint curWeaponEntityID = WeaponOperationUtil.GetCurWeaponEntityID(pawnEntity);
		Entity entity = world.GetEntity(curWeaponEntityID);
		if (entity != null && weaponEntityID != curWeaponEntityID)
		{
			if (!WeaponOperationUtil.HasWeaponByEntityID(pawnEntity, entity.ID))
			{
				SwitchWeaponMainState(world, entity, EWeaponMainStateType.WS_None);
			}
			else if (FilterSwitchWeaponCondition(world, entity, WeaponOperationUtil.GetCurWeaponEntityID(pawnEntity)))
			{
				SwitchWeaponMainState(world, entity, EWeaponMainStateType.WS_Inactive);
			}
			else
			{
				flag = false;
			}
		}
		if (flag && pawnEntity != null)
		{
			WeaponOperationUtil.ModifyPlayerCurrentWeaponComponent(world, pawnEntity, weaponId, weaponEntityID);
			uint curWeaponEntityID2 = WeaponOperationUtil.GetCurWeaponEntityID(pawnEntity);
			Entity entity2 = world.GetEntity(curWeaponEntityID2);
			if (entity2 != null)
			{
				PlayerCurrentWeaponComponent component = pawnEntity.GetComponent<PlayerCurrentWeaponComponent, Game>();
				pawnEntity.ModifyComponent<PlayerCurrentWeaponComponent, Game>(1);
				_ = component.ChangeCountAtSameFrame;
				_ = 1;
				SwitchWeaponMainState(world, entity2, EWeaponMainStateType.WS_TakeOut, pawnEntity);
			}
			else
			{
				flag = false;
			}
		}
		return flag;
	}

	public static void SwitchWeaponState<T>(World world, Entity wpEntity, T goToState, Entity ownerEntity = null) where T : Enum
	{
		if (!wpEntity.IsAutonomousEntity(world))
		{
			return;
		}
		if (goToState is EWeaponMainStateType)
		{
			EWeaponMainStateType targetMainState = (EWeaponMainStateType)((((object)goToState) is EWeaponMainStateType) ? ((object)goToState) : null);
			SwitchWeaponMainState(world, wpEntity, targetMainState, ownerEntity);
			return;
		}
		if (goToState is EWeaponUpperAdditiveStateType)
		{
			EWeaponUpperAdditiveStateType additiveStateType = (EWeaponUpperAdditiveStateType)((((object)goToState) is EWeaponUpperAdditiveStateType) ? ((object)goToState) : null);
			SwitchWeaponAdditiveState(world, wpEntity, additiveStateType);
			return;
		}
		throw new ArgumentException($"[Weapon] WeaponGotoStateType goToState={goToState} invalid type");
	}

	private static void SwitchWeaponMainState(World world, Entity wpEntity, EWeaponMainStateType targetMainState, Entity ownerEntity = null)
	{
		if (targetMainState != EWeaponMainStateType.WS_TakeOut || ownerEntity != null)
		{
			WeaponFireUtil.SetWeaponCurMainStateType(world, wpEntity, targetMainState);
		}
	}

	private static void SwitchWeaponAdditiveState(World world, Entity wpEntity, EWeaponUpperAdditiveStateType additiveStateType)
	{
		WeaponFireUtil.SetWeaponCurAdditiveStateType(world, wpEntity, additiveStateType);
	}

	public static void SetIsSkillDominateState(World world, Entity roleEntity, bool isSkillDominate)
	{
		if (roleEntity == null)
		{
			return;
		}
		PlayerCurrentWeaponComponent component = roleEntity.GetComponent<PlayerCurrentWeaponComponent, Game>();
		if (component == null)
		{
			return;
		}
		uint currentWeaponEntityId = component.CurrentWeaponEntityId;
		Entity entity = world.GetEntity(currentWeaponEntityId);
		if (entity != null)
		{
			WeaponFireStateComponent component2 = entity.GetComponent<WeaponFireStateComponent, Game>();
			if (component2 != null)
			{
				component2.m_IsSkillDominateWeapon = isSkillDominate;
				entity.ModifyComponent<WeaponFireStateComponent, Game>(1);
			}
		}
	}

	private static bool FilterSwitchWeaponCondition(World world, Entity wpEntity, uint weaponId)
	{
		return true;
	}

	public static void ResetWeaponClipAmountData(World world, Entity wpEntity, Entity ownerEntity, BaseFireLogicComponent fireLogic)
	{
		if (wpEntity == null)
		{
			return;
		}
		_ = wpEntity.ID;
		WeaponTagComponent component = wpEntity.GetComponent<WeaponTagComponent, Game>();
		if (component != null)
		{
			uint weaponId = component.WeaponId;
			if (fireLogic != null)
			{
				WeaponFireUtil.ResetWeaponClipDataComponent(world, wpEntity, ownerEntity, weaponId);
			}
		}
	}
}
