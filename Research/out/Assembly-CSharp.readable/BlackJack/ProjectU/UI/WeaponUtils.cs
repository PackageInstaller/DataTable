using System.Collections.Generic;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class WeaponUtils
{
	public static int GetWeaponHpMax(List<CommonPropertyInfo> p1, int p2)
	{
		int propValue = GetPropValue(p1, PropertiesId.PropertiesId_HpMaxWeaponBase_S);
		int num = Mathf.RoundToInt((float)(GetPropValue(p1, PropertiesId.PropertiesId_HpMaxWeapon_S) * p2) / 10000f);
		return propValue + num;
	}

	public static int GetWeaponAttack(List<CommonPropertyInfo> p1, int p2)
	{
		int propValue = GetPropValue(p1, PropertiesId.PropertiesId_AttackWeaponBase_S);
		int num = Mathf.RoundToInt((float)(GetPropValue(p1, PropertiesId.PropertiesId_AttackWeapon_S) * p2) / 10000f);
		return propValue + num;
	}

	public static int GetWeaponPhyDef(List<CommonPropertyInfo> p1, int p2)
	{
		int propValue = GetPropValue(p1, PropertiesId.PropertiesId_PhysicDefendWeaponBase_S);
		int num = Mathf.RoundToInt((float)(GetPropValue(p1, PropertiesId.PropertiesId_PhysicDefendWeapon_S) * p2) / 10000f);
		return propValue + num;
	}

	public static int GetWeaponMagicDef(List<CommonPropertyInfo> p1, int p2)
	{
		int propValue = GetPropValue(p1, PropertiesId.PropertiesId_MagicDefendWeaponBase_S);
		int num = Mathf.RoundToInt((float)(GetPropValue(p1, PropertiesId.PropertiesId_MagicDefendWeapon_S) * p2) / 10000f);
		return propValue + num;
	}

	public static int GetWeaponSprite(List<CommonPropertyInfo> p1, int p2)
	{
		int propValue = GetPropValue(p1, PropertiesId.PropertiesId_SpiritWeaponBase_S);
		int num = Mathf.RoundToInt((float)(GetPropValue(p1, PropertiesId.PropertiesId_SpiritWeapon_S) * p2) / 10000f);
		return propValue + num;
	}

	public static int GetCriticalRate(List<CommonPropertyInfo> p1, int p2)
	{
		return GetPropValue(p1, PropertiesId.PropertiesId_CriticalRateWeaponBase_S);
	}

	public static int GetPropValue(List<CommonPropertyInfo> p1, PropertiesId p2)
	{
		int num = 0;
		foreach (CommonPropertyInfo item in p1)
		{
			if (item.Id == p2)
			{
				num += item.Value;
			}
		}
		return num;
	}
}
