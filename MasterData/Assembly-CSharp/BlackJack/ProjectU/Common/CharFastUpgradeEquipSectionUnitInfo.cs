using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharFastUpgradeEquipSectionUnitInfo : CharFastUpgradeUnitBaseInfo
{
	[CompilerGenerated]
	private readonly Dictionary<CharacterEquipType, int> _0024QcA;

	public override int TargetLevel => Owner.TargetLevelConf.EquipSectionLevel;

	public Dictionary<CharacterEquipType, int> CurSectionLevels
	{
		[CompilerGenerated]
		get
		{
			return _0024QcA;
		}
	}

	public CharFastUpgradeEquipSectionUnitInfo(CharacterFastUpgradeInfo _1)
		: base(_1)
	{
		_0024QcA = new Dictionary<CharacterEquipType, int>(EqualityComparerConfigData.m_characterEquipTypeComparer);
		CurSectionLevels.set_Item(CharacterEquipType.CharacterEquipType_Cuirass, 0);
		CurSectionLevels.set_Item(CharacterEquipType.CharacterEquipType_Helmet, 0);
		CurSectionLevels.set_Item(CharacterEquipType.CharacterEquipType_Hangings, 0);
		CurSectionLevels.set_Item(CharacterEquipType.CharacterEquipType_Utensil, 0);
	}

	public override int _0024oCd()
	{
		int num = 0;
		if (CurSectionLevels == null)
		{
			return num;
		}
		foreach (KeyValuePair<CharacterEquipType, int> curSectionLevel in CurSectionLevels)
		{
			if (num == 0)
			{
				num = curSectionLevel.Value;
			}
			else if (curSectionLevel.Value < num)
			{
				num = curSectionLevel.Value;
			}
		}
		return num;
	}

	public override bool _0024OCd()
	{
		foreach (KeyValuePair<CharacterEquipType, int> curSectionLevel in CurSectionLevels)
		{
			if (curSectionLevel.Value < TargetLevel)
			{
				return true;
			}
		}
		return false;
	}
}
