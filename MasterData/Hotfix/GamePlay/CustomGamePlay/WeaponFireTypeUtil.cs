using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class WeaponFireTypeUtil
{
	public static bool IsSingleFireWeapon(World world, Entity wpEntity)
	{
		FireMode mode = FireMode.First;
		uint weaponId = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		return WeaponConfigManager.Manager.GetWeaponFireLogicData(world, weaponId, mode)?.FireLogicData.IsSingleShot ?? false;
	}

	public static bool IsChargingWeapon(World world, Entity wpEntity)
	{
		FireMode mode = FireMode.First;
		if (world == null || wpEntity == null)
		{
			return false;
		}
		uint weaponId = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		return WeaponConfigManager.Manager.GetWeaponFireLogicData(world, weaponId, mode)?.FireLogicData.IsChargingWeapon ?? false;
	}

	public static bool IsIgnoreCharging(World world, Entity wpEntity)
	{
		if (world == null || wpEntity == null)
		{
			return false;
		}
		return wpEntity.GetComponent<WeaponShotChargeComponent, Game>()?.IsCancelCharge ?? false;
	}

	public static void SetCancelCharging(World world, Entity wpEntity, bool value)
	{
		if (world != null && wpEntity != null)
		{
			WeaponShotChargeComponent component = wpEntity.GetComponent<WeaponShotChargeComponent, Game>();
			if (component != null)
			{
				component.IsCancelCharge = value;
			}
		}
	}
}
