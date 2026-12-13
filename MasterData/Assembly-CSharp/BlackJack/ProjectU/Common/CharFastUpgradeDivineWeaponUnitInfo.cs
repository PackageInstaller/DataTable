using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharFastUpgradeDivineWeaponUnitInfo : CharFastUpgradeUnitBaseInfo
{
	[CompilerGenerated]
	private Dictionary<int, int> _0024vcA;

	[CompilerGenerated]
	private bool _0024VcA;

	public override int TargetLevel => 0;

	public Dictionary<int, int> CurEnhanceUnitLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024vcA;
		}
		[CompilerGenerated]
		private set
		{
			_0024vcA = value;
		}
	}

	public bool CurSkillLearned
	{
		[CompilerGenerated]
		get
		{
			return _0024VcA;
		}
		[CompilerGenerated]
		set
		{
			_0024VcA = value;
		}
	}

	public CharFastUpgradeDivineWeaponUnitInfo(CharacterFastUpgradeInfo _1)
		: base(_1)
	{
		CurEnhanceUnitLevel = new Dictionary<int, int>();
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(Owner.CharId).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in divineWeaponInfo.EnhanceGroupInfoDic)
		{
			foreach (ConfigDataDivineWeaponEnhanceUnitInfo item2 in item.Value)
			{
				CurEnhanceUnitLevel.set_Item(item2.ID, 0);
			}
		}
	}

	public override int _0024qhd()
	{
		new Dictionary<DivineWeaponEnhanceGroupType, int>();
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(Owner.CharId).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo == null)
		{
			return 0;
		}
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in divineWeaponInfo.EnhanceGroupInfoDic)
		{
			if (item.Key == DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill)
			{
				continue;
			}
			List<ConfigDataDivineWeaponEnhanceUnitInfo> value = item.Value;
			for (int i = 0; i < value.Count; i++)
			{
				ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = value.get_Item(i);
				if (CurEnhanceUnitLevel.TryGetValue(configDataDivineWeaponEnhanceUnitInfo.ID, out var value2) && value2 > 0)
				{
					int num3 = 0;
					if (configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count > 0)
					{
						num3 = configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.get_Item(configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count - 1).Level;
					}
					if (value2 >= num3)
					{
						num2++;
					}
				}
				num++;
			}
		}
		num++;
		if (CurSkillLearned)
		{
			num2++;
		}
		return num2 * 100 / num;
	}

	public override int _0024Phd()
	{
		new Dictionary<DivineWeaponEnhanceGroupType, int>();
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(Owner.CharId).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo == null)
		{
			return 0;
		}
		ConfigDataCharacterFastUpgradeInfo targetLevelConf = Owner.TargetLevelConf;
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> pair in divineWeaponInfo.EnhanceGroupInfoDic)
		{
			DivineWeaponProcessInfo divineWeaponProcessInfo = targetLevelConf.DivineWeapon.Find((DivineWeaponProcessInfo divineWeaponProcessInfo2) => divineWeaponProcessInfo2.EnhanceType == pair.Key);
			if (divineWeaponProcessInfo == null)
			{
				continue;
			}
			if (divineWeaponProcessInfo.Process <= 0)
			{
				foreach (ConfigDataDivineWeaponEnhanceUnitInfo item in pair.Value)
				{
					_ = item;
					num++;
				}
				continue;
			}
			List<ConfigDataDivineWeaponEnhanceUnitInfo> value = pair.Value;
			for (int num3 = 0; num3 < value.Count; num3++)
			{
				value.get_Item(num3);
				if (num3 < divineWeaponProcessInfo.Process)
				{
					num2++;
				}
				num++;
			}
		}
		num++;
		if (targetLevelConf.DivineWeaponLevel > 0)
		{
			num2++;
		}
		return num2 * 100 / num;
	}

	public override bool _0024Qhd()
	{
		if (Owner.TargetLevelConf.DivineWeaponLevel > 0)
		{
			if (ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(Owner.CharId).Weapon.DivineWeaponInfo == null)
			{
				return false;
			}
			if (!CurSkillLearned)
			{
				return true;
			}
		}
		foreach (KeyValuePair<int, int> item in _0024fgb())
		{
			if (item.Value > 0)
			{
				if (!CurEnhanceUnitLevel.TryGetValue(item.Key, out var value))
				{
					return true;
				}
				if (value < item.Value)
				{
					return true;
				}
			}
		}
		return false;
	}

	public Dictionary<int, int> _0024fgb()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(Owner.CharId).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo == null)
		{
			return dictionary;
		}
		ConfigDataCharacterFastUpgradeInfo targetLevelConf = Owner.TargetLevelConf;
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> pair in divineWeaponInfo.EnhanceGroupInfoDic)
		{
			DivineWeaponProcessInfo divineWeaponProcessInfo = targetLevelConf.DivineWeapon.Find((DivineWeaponProcessInfo divineWeaponProcessInfo2) => divineWeaponProcessInfo2.EnhanceType == pair.Key);
			if (divineWeaponProcessInfo == null)
			{
				continue;
			}
			if (divineWeaponProcessInfo.Process <= 0)
			{
				foreach (ConfigDataDivineWeaponEnhanceUnitInfo item in pair.Value)
				{
					dictionary.set_Item(item.ID, 0);
				}
				continue;
			}
			List<ConfigDataDivineWeaponEnhanceUnitInfo> value = pair.Value;
			for (int num = 0; num < value.Count; num++)
			{
				ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = value.get_Item(num);
				if (num < divineWeaponProcessInfo.Process)
				{
					int value2 = 0;
					_ = configDataDivineWeaponEnhanceUnitInfo.ID;
					if (configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count > 0)
					{
						value2 = configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.get_Item(configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count - 1).Level;
					}
					dictionary.set_Item(configDataDivineWeaponEnhanceUnitInfo.ID, value2);
				}
				else
				{
					dictionary.set_Item(configDataDivineWeaponEnhanceUnitInfo.ID, 0);
				}
			}
		}
		return dictionary;
	}
}
