using System.Collections.Generic;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class WeaponUtils
{
	public static int GetWeaponHpMax(List<CommonPropertyInfo> _1, int _1)
	{
		int propValue = GetPropValue(_1, PropertiesId.PropertiesId_HpMaxWeaponBase_S);
		int num = Mathf.RoundToInt((float)(GetPropValue(_1, PropertiesId.PropertiesId_HpMaxWeapon_S) * _1) / 10000f);
		return propValue + num;
	}

	public static int GetWeaponAttack(List<CommonPropertyInfo> _1, int _1)
	{
		int propValue = GetPropValue(_1, PropertiesId.PropertiesId_AttackWeaponBase_S);
		int num = Mathf.RoundToInt((float)(GetPropValue(_1, PropertiesId.PropertiesId_AttackWeapon_S) * _1) / 10000f);
		return propValue + num;
	}

	public static int GetWeaponPhyDef(List<CommonPropertyInfo> _1, int _1)
	{
		int propValue = GetPropValue(_1, PropertiesId.PropertiesId_PhysicDefendWeaponBase_S);
		int num = Mathf.RoundToInt((float)(GetPropValue(_1, PropertiesId.PropertiesId_PhysicDefendWeapon_S) * _1) / 10000f);
		return propValue + num;
	}

	public static int GetWeaponMagicDef(List<CommonPropertyInfo> _1, int _1)
	{
		int propValue = GetPropValue(_1, PropertiesId.PropertiesId_MagicDefendWeaponBase_S);
		int num = Mathf.RoundToInt((float)(GetPropValue(_1, PropertiesId.PropertiesId_MagicDefendWeapon_S) * _1) / 10000f);
		return propValue + num;
	}

	public static int GetWeaponSprite(List<CommonPropertyInfo> _1, int _1)
	{
		int propValue = GetPropValue(_1, PropertiesId.PropertiesId_SpiritWeaponBase_S);
		int num = Mathf.RoundToInt((float)(GetPropValue(_1, PropertiesId.PropertiesId_SpiritWeapon_S) * _1) / 10000f);
		return propValue + num;
	}

	public static int GetCriticalRate(List<CommonPropertyInfo> _1, int _1)
	{
		return GetPropValue(_1, PropertiesId.PropertiesId_CriticalRateWeaponBase_S);
	}

	public static int GetPropValue(List<CommonPropertyInfo> _1, PropertiesId _1)
	{
		int num = 0;
		foreach (CommonPropertyInfo item in _1)
		{
			if (item.Id == _1)
			{
				num += item.Value;
			}
		}
		return num;
	}
}
