using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class CharInstanceDivineWeaponInfo : IEquatable<CharInstanceDivineWeaponInfo>
{
	public List<CharacterDivineWeaponEnhanceUnitInfo> UnitInfos = new List<CharacterDivineWeaponEnhanceUnitInfo>();

	public bool Equals(CharInstanceDivineWeaponInfo _1)
	{
		if (UnitInfos.Count != _1.UnitInfos.Count)
		{
			return false;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (CharacterDivineWeaponEnhanceUnitInfo unitInfo in _1.UnitInfos)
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

	public CharInstanceDivineWeaponInfo _0024vFb()
	{
		CharInstanceDivineWeaponInfo copy = new CharInstanceDivineWeaponInfo();
		UnitInfos.ForEach((CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo) =>
		{
			copy.UnitInfos.Add(characterDivineWeaponEnhanceUnitInfo.Copy());
		});
		return copy;
	}

	public int _0024VFb()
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
