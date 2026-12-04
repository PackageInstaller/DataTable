using CSnap.Core;
using Entitas;
using cfg;
using cfg.GamePlay;
using cfg.XGameplay;

namespace CustomGamePlay;

public class WeaponTypeUtil
{
	public const string WeaponPersistenceConfigInstantSniper = "WeaponPersistenceConfigInstantSniper";

	public const string WeaponPersistenceConfigInstant = "WeaponPersistenceConfigInstant";

	public static WeaponType GetWeaponType(uint weaponId)
	{
		uint num = weaponId / 10000000 % 10;
		if (num != 0 && num < 9)
		{
			return (WeaponType)num;
		}
		return WeaponType.None;
	}

	public static EWeaponFireLogicType GetWeaponFireLogicType(World world, uint weaponId)
	{
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(world, weaponId);
		return GetWeaponFireLogicType(weaponId, weaponPersistenceConfigData);
	}

	public static EWeaponFireLogicType GetWeaponFireLogicType(uint weaponId, WeaponPersistenceConfigComponentData data)
	{
		return (EWeaponFireLogicType)(data?.FireLogicType ?? 3);
	}

	public static bool IsSniperGun(uint weaponId)
	{
		WeaponType weaponType = GetWeaponType(weaponId);
		MainWeaponSubType2 mainWeaponSubType = GetMainWeaponSubType2(weaponId);
		if (weaponType == WeaponType.MainWeapon)
		{
			return mainWeaponSubType == MainWeaponSubType2.SniperGun;
		}
		return false;
	}

	public static bool IsSniperGun(Entity weaponEntity)
	{
		WeaponTagComponent component = weaponEntity.GetComponent<WeaponTagComponent, Game>();
		if (component == null)
		{
			return false;
		}
		return IsSniperGun(component.WeaponId);
	}

	public static bool IsShotGun(uint weaponId)
	{
		WeaponType weaponType = GetWeaponType(weaponId);
		MainWeaponSubType2 mainWeaponSubType = GetMainWeaponSubType2(weaponId);
		if (weaponType == WeaponType.MainWeapon)
		{
			return mainWeaponSubType == MainWeaponSubType2.ShotGun;
		}
		return false;
	}

	public static bool IsDualGun(World attachedWorld, Entity weaponEntity)
	{
		return WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, weaponEntity)?.IsDual ?? false;
	}

	public static bool IsDualGun(World attachedWorld, uint weaponId)
	{
		return WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, weaponId)?.IsDual ?? false;
	}

	public static bool IsShotGun(Entity weaponEntity)
	{
		WeaponTagComponent component = weaponEntity.GetComponent<WeaponTagComponent, Game>();
		if (component == null)
		{
			return false;
		}
		return IsShotGun(component.WeaponId);
	}

	public static WeaponPersistenceConfigComponentData GetWeaponPersistenceConfigData(World world, int weaponId)
	{
		Tables tables = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		WeaponDataConfig weaponDataConfig = tables.TbWeaponDataConfig.Get(weaponId);
		if (weaponDataConfig == null)
		{
			return null;
		}
		string weaponConfigName = weaponDataConfig.WeaponConfigName;
		WeaponPersistenceConfigComponentData weaponPersistenceConfigComponentData = null;
		if (weaponConfigName.StartsWith("WeaponPersistenceConfigInstantSniper"))
		{
			return tables.TbWeaponPersistenceConfigInstantSniperData.Get(weaponId);
		}
		if (weaponConfigName.StartsWith("WeaponPersistenceConfigInstant"))
		{
			return tables.TbWeaponPersistenceConfigInstantData.Get(weaponId);
		}
		return tables.TbWeaponPersistenceConfigInstantData.Get(weaponId);
	}

	public static WeaponPersistenceConfigComponentData GetWeaponPersistenceConfigData(Tables tables, int weaponId)
	{
		if (tables == null)
		{
			return null;
		}
		WeaponDataConfig weaponDataConfig = tables.TbWeaponDataConfig.Get(weaponId);
		if (weaponDataConfig == null)
		{
			return null;
		}
		string weaponConfigName = weaponDataConfig.WeaponConfigName;
		WeaponPersistenceConfigComponentData weaponPersistenceConfigComponentData = null;
		if (weaponConfigName.StartsWith("WeaponPersistenceConfigInstantSniper"))
		{
			return tables.TbWeaponPersistenceConfigInstantSniperData.Get(weaponId);
		}
		if (weaponConfigName.StartsWith("WeaponPersistenceConfigInstant"))
		{
			return tables.TbWeaponPersistenceConfigInstantData.Get(weaponId);
		}
		return tables.TbWeaponPersistenceConfigInstantData.Get(weaponId);
	}

	public static bool WeaponHasScope(World world, uint weaponId)
	{
		Tables tables = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		WeaponDataConfig weaponDataConfig = tables.TbWeaponDataConfig.Get((int)weaponId);
		if (weaponDataConfig == null)
		{
			return false;
		}
		if (weaponDataConfig.WeaponConfigName.StartsWith("WeaponPersistenceConfigInstantSniper"))
		{
			tables.TbWeaponPersistenceConfigInstantSniperData.Get((int)weaponId);
			return true;
		}
		return false;
	}

	public static bool WeaponHasEnergyBuffAddition(World world, Entity weaponEntity)
	{
		if (weaponEntity == null)
		{
			return false;
		}
		WeaponParamLocalComponent component = weaponEntity.GetComponent<WeaponParamLocalComponent, Game>();
		if (component == null)
		{
			return false;
		}
		foreach (WeaponAdditionFireLogicComponent item in component?.AllAdditionFireLogics)
		{
			if (item.AdditionFireLogicType == EWeaponAdditionFireLogicType.EnergyBuff)
			{
				return true;
			}
		}
		return false;
	}

	public static MainWeaponSubType2 GetMainWeaponSubType2(uint weaponid)
	{
		uint num = weaponid / 1000000 % 10;
		if (num != 0 && num < 9)
		{
			return (MainWeaponSubType2)num;
		}
		return MainWeaponSubType2.None;
	}

	public static MainWeaponSubType2 GetMainWeaponSubType2(Entity weaponEntity)
	{
		WeaponTagComponent component = weaponEntity.GetComponent<WeaponTagComponent, Game>();
		if (component == null)
		{
			return MainWeaponSubType2.None;
		}
		return GetMainWeaponSubType2(component.WeaponId);
	}
}
