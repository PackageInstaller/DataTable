using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class CharInstanceDivineWeaponInfo : IEquatable<CharInstanceDivineWeaponInfo>
{
	public List<CharacterDivineWeaponEnhanceUnitInfo> UnitInfos = new List<CharacterDivineWeaponEnhanceUnitInfo>();

	public bool Equals(CharInstanceDivineWeaponInfo p1)
	{
		if (UnitInfos.Count != p1.UnitInfos.Count)
		{
			return false;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (CharacterDivineWeaponEnhanceUnitInfo unitInfo in p1.UnitInfos)
		{
			dictionary.set_Item(unitInfo.UnitId, unitInfo.Level);
		}
		int value = 0;
		foreach (CharacterDivineWeaponEnhanceUnitInfo unitInfo2 in UnitInfos)
		{
			if (!dictionary.TryGetValue(unitInfo2.UnitId, out value))
			{
				return false;
			}
			if (unitInfo2.Level != value)
			{
				return false;
			}
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public CharInstanceDivineWeaponInfo _0024DGb()
	{
		CharInstanceDivineWeaponInfo copy = new CharInstanceDivineWeaponInfo();
		UnitInfos.ForEach((CharacterDivineWeaponEnhanceUnitInfo p1) =>
		{
			copy.UnitInfos.Add(p1.Copy());
		});
		return copy;
	}

	public int _0024eGb()
	{
		foreach (CharacterDivineWeaponEnhanceUnitInfo unitInfo in UnitInfos)
		{
			if (unitInfo.Config.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_SkillUnit)
			{
				return unitInfo.Level;
			}
		}
		return 0;
	}
}
