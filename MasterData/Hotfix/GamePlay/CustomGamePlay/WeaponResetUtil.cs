#define LOG_PUBLISH
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class WeaponResetUtil
{
	public static void ChangeWeaponChangedFlag(Entity roleEntity)
	{
		roleEntity.AddTag(31);
		Log.Publish($"[ResetWeapon]:role={roleEntity?.ID} Need PlayerNeedResetWeaponsFlag");
	}

	public static void ResetWeaponAdditiveState(World world, Entity roleEntity)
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
				component2.m_IsAiming = false;
				component2.m_IsSkillDominateWeapon = false;
				entity.ModifyComponent<WeaponFireStateComponent, Game>(1);
			}
			WeaponManagerUtil.SwitchWeaponState(world, entity, EWeaponUpperAdditiveStateType.None, roleEntity);
		}
	}

	public static void ResetWeaponIsAimingByRole(World world, Entity roleEntity)
	{
		if (roleEntity == null)
		{
			return;
		}
		PlayerCurrentWeaponComponent component = roleEntity.GetComponent<PlayerCurrentWeaponComponent, Game>();
		if (component != null)
		{
			uint currentWeaponEntityId = component.CurrentWeaponEntityId;
			Entity entity = world.GetEntity(currentWeaponEntityId);
			if (entity != null)
			{
				ResetWeaponIsAimingByWeapon(entity);
			}
		}
	}

	public static void ResetWeaponIsAimingByWeapon(Entity weaponEntity)
	{
		WeaponFireStateComponent component = weaponEntity.GetComponent<WeaponFireStateComponent, Game>();
		if (component != null)
		{
			component.m_IsAiming = false;
			weaponEntity.ModifyComponent<WeaponFireStateComponent, Game>(1);
		}
	}
}
