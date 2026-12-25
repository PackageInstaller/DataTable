using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.UI;

public static class ArtifactUtils
{
	public static void GetEnhanceGroupTypAndIndex(StaticActor p1, ConfigDataDivineWeaponEnhanceUnitInfo p2, ref DivineWeaponEnhanceGroupType p3, ref int p4)
	{
		ConfigDataDivineWeaponInfo configDataDivineWeaponInfo = p1._0024vOd()._0024wmd();
		p3 = p2.GroupType;
		List<ConfigDataDivineWeaponEnhanceUnitInfo> value = null;
		if (!configDataDivineWeaponInfo.EnhanceGroupInfoDic.TryGetValue(p3, out value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (p2.ID == value.get_Item(i).ID)
			{
				p4 = i;
			}
		}
	}

	public static void GetDivineWeaponConf(int p1)
	{
	}

	public static ConfigDataDivineWeaponEnhanceUnitLevelInfo GetUnitLevelConf(int p1, int p2)
	{
		if (!(GameStaticVar.gamePlayer._0024snD(p1) is StaticActor staticActor))
		{
			return null;
		}
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = staticActor._0024Vmd(p2);
		if (characterDivineWeaponEnhanceUnitInfo == null)
		{
			return null;
		}
		int p3 = ((characterDivineWeaponEnhanceUnitInfo.Level <= 0) ? 1 : characterDivineWeaponEnhanceUnitInfo.Level);
		return characterDivineWeaponEnhanceUnitInfo.GetLevelConf(p3);
	}

	public static void UpdateOtherArtifactRedPoint(StaticActor p1)
	{
		IStaticActorCompDivineWeapon staticActorCompDivineWeapon = p1._0024vOd();
		if (staticActorCompDivineWeapon == null)
		{
			return;
		}
		ConfigDataDivineWeaponInfo configDataDivineWeaponInfo = staticActorCompDivineWeapon._0024wmd();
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
					string p2 = Singleton<RedPointSystem>.Instance._0024aqb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_DIVINE_ID, p1._0024IJC(), item2.ID);
					Singleton<RedPointSystem>.Instance._0024WPb(p2, 0);
				}
			}
		}
	}

	public static void UpdateArtifactRedPoint(StaticActor p1)
	{
		if (p1 == null)
		{
			return;
		}
		ConfigDataDivineWeaponInfo configDataDivineWeaponInfo = p1._0024vOd()._0024wmd();
		if (configDataDivineWeaponInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in configDataDivineWeaponInfo.EnhanceGroupInfoDic)
		{
			foreach (ConfigDataDivineWeaponEnhanceUnitInfo item2 in item.Value)
			{
				UpdateSingleUnitRedPoint(p1, item2);
			}
		}
	}

	public static void UpdateSingleUnitRedPoint(StaticActor p1, ConfigDataDivineWeaponEnhanceUnitInfo p2)
	{
		if (p2 != null)
		{
			DivineWeaponEnhanceGroupType p3 = DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Attack;
			int p4 = 0;
			GetEnhanceGroupTypAndIndex(p1, p2, ref p3, ref p4);
			int p5 = 0;
			bool flag = GameStaticVar.gamePlayer._0024tND(p1._0024IJC(), p3, p4, out p5);
			string p6 = Singleton<RedPointSystem>.Instance._0024aqb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL_HEROID_DETAIL_WEAPON_DIVINE_ID, p1._0024IJC(), p2.ID);
			Singleton<RedPointSystem>.Instance._0024WPb(p6, flag ? 1 : 0);
		}
	}

	public static bool IsDivineUnlock(IStaticActor p1)
	{
		if (!p1._0024Tmd())
		{
			return false;
		}
		ConfigDataDivineWeaponInfo configDataDivineWeaponInfo = p1._0024wmd();
		if (configDataDivineWeaponInfo == null || p1._0024JNd().Grade < configDataDivineWeaponInfo.WeaponGrade)
		{
			return false;
		}
		return p1._0024zmd();
	}

	public static bool IsDivineQuestComplete(StaticActor p1)
	{
		if (p1._0024JNd().Config.GradeInfos.Count < 5 || p1._0024wmd() == null)
		{
			return false;
		}
		foreach (int achievement in p1._0024wmd().Achievements)
		{
			if (!DestinyUIUtility.IsAchComplete(ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(achievement), p1))
			{
				return false;
			}
		}
		return true;
	}

	public static bool UseNewDivineWeapon(StaticActor p1)
	{
		return p1._0024wmd()?.Achievements.IsNullOrEmpty() ?? false;
	}

	public static bool IsNewDivineWeaponDivineUnlock(StaticActor p1)
	{
		if (!p1._0024Tmd())
		{
			return false;
		}
		ConfigDataDivineWeaponInfo configDataDivineWeaponInfo = p1._0024wmd();
		if (configDataDivineWeaponInfo == null || p1._0024JNd().Grade < configDataDivineWeaponInfo.WeaponGrade)
		{
			return false;
		}
		return true;
	}

	public static void GetArtifactGroupNum(StaticActor p1, DivineWeaponEnhanceGroupType p2, ref int p3)
	{
		Dictionary<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> enhanceGroupInfoDic = p1._0024vOd()._0024wmd().EnhanceGroupInfoDic;
		p3 = 0;
		if (!enhanceGroupInfoDic.TryGetValue(p2, out var value))
		{
			return;
		}
		foreach (ConfigDataDivineWeaponEnhanceUnitInfo item in value)
		{
			CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = p1._0024Vmd(item.ID);
			if (characterDivineWeaponEnhanceUnitInfo != null)
			{
				p3 += characterDivineWeaponEnhanceUnitInfo.Level;
			}
		}
	}

	public static bool IsStaryCryOpen(StaticActor p1)
	{
		ConfigDataDivineWeaponInfo configDataDivineWeaponInfo = p1._0024vOd()._0024wmd();
		if (configDataDivineWeaponInfo == null)
		{
			return false;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in configDataDivineWeaponInfo.EnhanceGroupInfoDic)
		{
			foreach (ConfigDataDivineWeaponEnhanceUnitInfo item2 in item.Value)
			{
				if (p1._0024Vmd(item2.ID).Level > 0 && item2.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_StarCrystalUnit)
				{
					return true;
				}
			}
		}
		return false;
	}
}
