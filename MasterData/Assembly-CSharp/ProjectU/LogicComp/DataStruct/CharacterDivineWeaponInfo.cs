using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace ProjectU.LogicComp.DataStruct;

public class CharacterDivineWeaponInfo
{
	public Dictionary<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> GroupTypeUnitInfosDict = new Dictionary<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>>();

	public int DivineWeaponId { get; private set; }

	public ConfigDataDivineWeaponInfo Config { get; private set; }

	public CharacterDivineWeaponInfo()
	{
	}

	public CharacterDivineWeaponInfo(int _1)
	{
		DivineWeaponId = _1;
		Config = ConfigDataLoader.Instance.GetConfigDataDivineWeaponInfo(_1);
	}

	public CharacterDivineWeaponInfo(ConfigDataDivineWeaponInfo _1)
	{
		if (_1 != null)
		{
			DivineWeaponId = _1.ID;
			Config = _1;
		}
	}

	public void InitData(bool _1 = false)
	{
		if (!HaveDivineWeapon())
		{
			return;
		}
		GroupTypeUnitInfosDict.Clear();
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in Config.EnhanceGroupInfoDic)
		{
			List<CharacterDivineWeaponEnhanceUnitInfo> list = new List<CharacterDivineWeaponEnhanceUnitInfo>();
			for (int i = 0; i < item.Value.Count; i++)
			{
				int num = (_1 ? item.Value.get_Item(i).UnitLevelInfos.Count : 0);
				list.Add(new CharacterDivineWeaponEnhanceUnitInfo(item.Value.get_Item(i).ID, num));
			}
			GroupTypeUnitInfosDict.set_Item(item.Key, list);
		}
	}

	public CharacterDivineWeaponInfo Copy()
	{
		CharacterDivineWeaponInfo characterDivineWeaponInfo = new CharacterDivineWeaponInfo(DivineWeaponId);
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> item in GroupTypeUnitInfosDict)
		{
			List<CharacterDivineWeaponEnhanceUnitInfo> list = new List<CharacterDivineWeaponEnhanceUnitInfo>();
			for (int i = 0; i < item.Value.Count; i++)
			{
				list.Add(new CharacterDivineWeaponEnhanceUnitInfo(item.Value.get_Item(i).UnitId, item.Value.get_Item(i).Level));
			}
			characterDivineWeaponInfo.GroupTypeUnitInfosDict.set_Item(item.Key, list);
		}
		return characterDivineWeaponInfo;
	}

	public static CharacterDivineWeaponInfo BuildMaxed(ConfigDataDivineWeaponInfo _1)
	{
		CharacterDivineWeaponInfo characterDivineWeaponInfo = new CharacterDivineWeaponInfo(_1);
		if (characterDivineWeaponInfo.HaveDivineWeapon())
		{
			characterDivineWeaponInfo.InitData(_1: true);
		}
		return characterDivineWeaponInfo;
	}

	public bool HaveDivineWeapon()
	{
		if (DivineWeaponId <= 0 || Config == null)
		{
			return false;
		}
		return true;
	}

	public List<CharacterDivineWeaponEnhanceUnitInfo> GetEnhancedUnitInfos()
	{
		List<CharacterDivineWeaponEnhanceUnitInfo> list = new List<CharacterDivineWeaponEnhanceUnitInfo>();
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> item in GroupTypeUnitInfosDict)
		{
			foreach (CharacterDivineWeaponEnhanceUnitInfo item2 in item.Value)
			{
				if (item2.Level > 0)
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public int GetDivineWeaponSkillLevel()
	{
		if (!HaveDivineWeapon())
		{
			return 0;
		}
		List<CharacterDivineWeaponEnhanceUnitInfo> value = null;
		if (GroupTypeUnitInfosDict.TryGetValue(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, out value) && value.Count > 0)
		{
			return value.get_Item(0).Level;
		}
		return 0;
	}

	public static CharacterDivineWeaponInfo BuildFromInstance(ConfigDataDivineWeaponInfo _1, CharInstanceDivineWeaponInfo _1)
	{
		CharacterDivineWeaponInfo characterDivineWeaponInfo = new CharacterDivineWeaponInfo(_1);
		if (!characterDivineWeaponInfo.HaveDivineWeapon())
		{
			return characterDivineWeaponInfo;
		}
		characterDivineWeaponInfo.InitData();
		foreach (CharacterDivineWeaponEnhanceUnitInfo info in _1.UnitInfos)
		{
			DivineWeaponEnhanceGroupType groupType = info.Config.GroupType;
			if (characterDivineWeaponInfo.GroupTypeUnitInfosDict.ContainsKey(groupType))
			{
				CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = characterDivineWeaponInfo.GroupTypeUnitInfosDict.get_Item(groupType).FirstOrDefault((CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo2) => characterDivineWeaponEnhanceUnitInfo2.UnitId == info.UnitId);
				if (characterDivineWeaponEnhanceUnitInfo != null)
				{
					characterDivineWeaponEnhanceUnitInfo.Level = info.Level;
				}
			}
		}
		return characterDivineWeaponInfo;
	}
}
