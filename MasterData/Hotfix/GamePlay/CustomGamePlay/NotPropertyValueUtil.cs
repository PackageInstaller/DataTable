using CSnap.Core;
using Entitas;
using cfg.GamePlay;

namespace CustomGamePlay;

public class NotPropertyValueUtil
{
	public static float GetFinalNotPropertyValue(World world, uint entityId, ENotPropertyEnum notPropertyEnum, out bool foundSuccess)
	{
		foundSuccess = false;
		float finalValue = 0f;
		Entity entity = world.GetEntity(entityId);
		if (entity == null)
		{
			return finalValue;
		}
		switch (notPropertyEnum)
		{
		case ENotPropertyEnum.CurrentWeaponClipAmmo:
			GetFinalCurrentWeaponClipAmmoByRole(world, entity, ref finalValue, ref foundSuccess);
			break;
		case ENotPropertyEnum.CurrentWeaponClipMaxAmmo:
			GetFinalCurrentWeaponClipMaxAmmoByRole(world, entity, ref finalValue, ref foundSuccess);
			break;
		}
		return finalValue;
	}

	public static void GetFinalCurrentWeaponClipAmmoByRole(World world, Entity roleEntity, ref float finalValue, ref bool foundSuccess)
	{
		if (!PawnUtil.IsEntityRole(roleEntity.ID))
		{
			finalValue = 0f;
			foundSuccess = false;
		}
		else
		{
			Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(roleEntity, world);
			GetFinalCurrentWeaponClipAmmoByWeapon(world, currentWeaponEntity, ref finalValue, ref foundSuccess);
		}
	}

	public static void GetFinalCurrentWeaponClipAmmoByWeapon(World world, Entity wpEntity, ref float finalValue, ref bool foundSuccess)
	{
		if (wpEntity == null)
		{
			finalValue = 0f;
			foundSuccess = false;
			return;
		}
		FireMode fireMode = FireMode.First;
		ClipDataComponent weaponClipComponent = WeaponFireUtil.GetWeaponClipComponent(world, wpEntity);
		if (weaponClipComponent == null)
		{
			finalValue = 0f;
			foundSuccess = false;
		}
		else
		{
			ushort ammoCount = weaponClipComponent.GetAmmoCount(fireMode);
			finalValue = (int)ammoCount;
			foundSuccess = true;
		}
	}

	public static void GetFinalCurrentWeaponClipMaxAmmoByRole(World world, Entity roleEntity, ref float finalValue, ref bool foundSuccess)
	{
		if (!PawnUtil.IsEntityRole(roleEntity.ID))
		{
			finalValue = 0f;
			foundSuccess = false;
		}
		else
		{
			Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(roleEntity, world);
			GetFinalCurrentWeaponClipMaxAmmoByRoleAndWeapon(world, roleEntity, currentWeaponEntity, ref finalValue, ref foundSuccess);
		}
	}

	public static void GetFinalCurrentWeaponClipMaxAmmoByRoleAndWeapon(World world, Entity roleEntity, Entity wpEntity, ref float finalValue, ref bool foundSuccess)
	{
		if (wpEntity == null)
		{
			finalValue = 0f;
			foundSuccess = false;
			return;
		}
		FireMode fireMode = FireMode.First;
		BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, wpEntity, fireMode);
		if (WeaponFireUtil.GetWeaponClipComponent(world, wpEntity) == null)
		{
			finalValue = 0f;
			foundSuccess = false;
		}
		else
		{
			ushort finalMaxClipAmmo = WeaponUtil.GetFinalMaxClipAmmo(world, wpEntity, roleEntity, weaponFireLogicValue.ClipAmmoCount);
			finalValue = (int)finalMaxClipAmmo;
			foundSuccess = true;
		}
	}
}
