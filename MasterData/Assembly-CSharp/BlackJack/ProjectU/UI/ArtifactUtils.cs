using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.UI;

public static class ArtifactUtils
{
	public static void GetEnhanceGroupTypAndIndex(StaticActor _1, ConfigDataDivineWeaponEnhanceUnitInfo _1, ref DivineWeaponEnhanceGroupType _1, ref int _1)
	{
		ConfigDataDivineWeaponInfo configDataDivineWeaponInfo = _1._0024qjd()._0024RGd();
		_1 = _1.GroupType;
		List<ConfigDataDivineWeaponEnhanceUnitInfo> value = null;
		if (!configDataDivineWeaponInfo.EnhanceGroupInfoDic.TryGetValue(_1, out value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (_1.ID == value.get_Item(i).ID)
			{
				_1 = i;
			}
		}
	}

	public static void GetDivineWeaponConf(int _1)
	{
	}

	public static ConfigDataDivineWeaponEnhanceUnitLevelInfo GetUnitLevelConf(int _1, int _1)
	{
		if (!(GameStaticVar.gamePlayer._0024ahD(_1) is StaticActor staticActor))
		{
			return null;
		}
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = staticActor._0024rGd(_1);
		if (characterDivineWeaponEnhanceUnitInfo == null)
		{
			return null;
		}
		int num = ((characterDivineWeaponEnhanceUnitInfo.Level <= 0) ? 1 : characterDivineWeaponEnhanceUnitInfo.Level);
		return characterDivineWeaponEnhanceUnitInfo.GetLevelConf(num);
	}

	public static void UpdateOtherArtifactRedPoint(StaticActor _1)
	{
		IStaticActorCompDivineWeapon staticActorCompDivineWeapon = _1._0024qjd();
		if (staticActorCompDivineWeapon == null)
		{
			return;
		}
		ConfigDataDivineWeaponInfo configDataDivineWeaponInfo = staticActorCompDivineWeapon._0024RGd();
		if (configDataDivineWeaponInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in configDataDivineWeaponInfo.EnhanceGroupInfoDic)
		{
			foreach (ConfigDataDivineWeaponEnhanceUnitInfo item2 in item.Value)
			{
				if (item2 != null)
				{
					string text = Singleton<RedPointSystem>.Instance._0024ppb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_DIVINE_ID, _1._0024QeC(), item2.ID);
					Singleton<RedPointSystem>.Instance._0024Lpb(text, 0);
				}
			}
		}
	}

	public static void UpdateArtifactRedPoint(StaticActor _1)
	{
		if (_1 == null)
		{
			return;
		}
		ConfigDataDivineWeaponInfo configDataDivineWeaponInfo = _1._0024qjd()._0024RGd();
		if (configDataDivineWeaponInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in configDataDivineWeaponInfo.EnhanceGroupInfoDic)
		{
			foreach (ConfigDataDivineWeaponEnhanceUnitInfo item2 in item.Value)
			{
				UpdateSingleUnitRedPoint(_1, item2);
			}
		}
	}

	public static void UpdateSingleUnitRedPoint(StaticActor _1, ConfigDataDivineWeaponEnhanceUnitInfo _1)
	{
		if (_1 != null)
		{
			DivineWeaponEnhanceGroupType _2 = DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Attack;
			int _3 = 0;
			GetEnhanceGroupTypAndIndex(_1, _1, ref _2, ref _3);
			int _4 = 0;
			bool flag = GameStaticVar.gamePlayer._0024bHD(_1._0024QeC(), _2, _3, out _4);
			string text = Singleton<RedPointSystem>.Instance._0024ppb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_DIVINE_ID, _1._0024QeC(), _1.ID);
			Singleton<RedPointSystem>.Instance._0024Lpb(text, flag ? 1 : 0);
		}
	}

	public static bool IsDivineUnlock(IStaticActor _1)
	{
		if (!_1._0024pGd())
		{
			return false;
		}
		ConfigDataDivineWeaponInfo configDataDivineWeaponInfo = _1._0024RGd();
		if (configDataDivineWeaponInfo == null || _1._0024fid().Grade < configDataDivineWeaponInfo.WeaponGrade)
		{
			return false;
		}
		return _1._0024UGd();
	}

	public static bool IsDivineQuestComplete(StaticActor _1)
	{
		if (_1._0024fid().Config.GradeInfos.Count < 5 || _1._0024RGd() == null)
		{
			return false;
		}
		foreach (int achievement in _1._0024RGd().Achievements)
		{
			if (!DestinyUIUtility.IsAchComplete(ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(achievement), _1))
			{
				return false;
			}
		}
		return true;
	}

	public static bool UseNewDivineWeapon(StaticActor _1)
	{
		return _1._0024RGd()?.Achievements.IsNullOrEmpty() ?? false;
	}

	public static bool IsNewDivineWeaponDivineUnlock(StaticActor _1)
	{
		if (!_1._0024pGd())
		{
			return false;
		}
		ConfigDataDivineWeaponInfo configDataDivineWeaponInfo = _1._0024RGd();
		if (configDataDivineWeaponInfo == null || _1._0024fid().Grade < configDataDivineWeaponInfo.WeaponGrade)
		{
			return false;
		}
		return true;
	}

	public static void GetArtifactGroupNum(StaticActor _1, DivineWeaponEnhanceGroupType _1, ref int _1)
	{
		Dictionary<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> enhanceGroupInfoDic = _1._0024qjd()._0024RGd().EnhanceGroupInfoDic;
		_1 = 0;
		if (!enhanceGroupInfoDic.TryGetValue(_1, out var value))
		{
			return;
		}
		foreach (ConfigDataDivineWeaponEnhanceUnitInfo item in value)
		{
			CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _1._0024rGd(item.ID);
			if (characterDivineWeaponEnhanceUnitInfo != null)
			{
				_1 += characterDivineWeaponEnhanceUnitInfo.Level;
			}
		}
	}

	public static bool IsStaryCryOpen(StaticActor _1)
	{
		ConfigDataDivineWeaponInfo configDataDivineWeaponInfo = _1._0024qjd()._0024RGd();
		if (configDataDivineWeaponInfo == null)
		{
			return false;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in configDataDivineWeaponInfo.EnhanceGroupInfoDic)
		{
			foreach (ConfigDataDivineWeaponEnhanceUnitInfo item2 in item.Value)
			{
				if (_1._0024rGd(item2.ID).Level > 0 && item2.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_StarCrystalUnit)
				{
					return true;
				}
			}
		}
		return false;
	}
}
