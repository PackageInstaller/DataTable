using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public static class ConditionDescribe
{
	public static readonly List<UnLockHintInfo> EmptyUnLockHintInfos = new List<UnLockHintInfo>();

	private static string ErrString => ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNoConfig);

	public static bool IsConditionMatch(ConditionInfo p1, out int p2)
	{
		p2 = 0;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 == null || projectUPlayerContext == null)
		{
			return true;
		}
		return projectUPlayerContext.GamePlayer._0024BQD(p1, out p2);
	}

	public static List<UnLockHintInfo> GetUnlockList(IEnumerable<ConditionInfo> p1)
	{
		List<UnLockHintInfo> emptyUnLockHintInfos = EmptyUnLockHintInfos;
		emptyUnLockHintInfos.Clear();
		if (p1 == null)
		{
			return emptyUnLockHintInfos;
		}
		int p2 = 0;
		foreach (ConditionInfo item in p1)
		{
			bool p3 = IsConditionMatch(item, out p2);
			string stringFromCondition = GetStringFromCondition(item, p2);
			emptyUnLockHintInfos.Add(new UnLockHintInfo(stringFromCondition, p3));
		}
		return emptyUnLockHintInfos;
	}

	public static string GetStringFromCondition(ConditionInfo p1, int p2 = 0)
	{
		if (p1 == null)
		{
			return ErrString;
		}
		int num = p2;
		if (num == 0)
		{
			switch (p1.CondType)
			{
			case ConditionType.ConditionType_PlayerLevel:
				num = 2006;
				break;
			case ConditionType.ConditionType_CharacterLevel:
				num = 3212;
				break;
			case ConditionType.ConditionType_Scenario:
				num = 3108;
				break;
			case ConditionType.ConditionType_Rift:
				num = 3306;
				break;
			case ConditionType.ConditionType_CampDialog:
				num = 5402;
				break;
			case ConditionType.ConditionType_Mession:
				num = 4605;
				break;
			case ConditionType.ConditionType_Achievement:
				num = 3400;
				break;
			case ConditionType.ConditionType_OwnCharacter:
				num = 3200;
				break;
			}
		}
		return GetStringFromErrorCode(num, p1.P1, p1.P2);
	}

	private static string GetStringFromErrorCode(int p1, int p2 = 0, int p3 = 0)
	{
		string result = ConfigDataUtils._0024Thb(p1);
		string empty = string.Empty;
		_ = string.Empty;
		switch (p1)
		{
		case 2006:
			result = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_RiftChapterUnlockConditionType_PlayerLevel), p2);
			break;
		case 3200:
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
			empty = ((configDataCharacterInfo != null) ? ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey) : empty);
			result = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_RiftSectionUnlockConditionType_Character), empty);
			break;
		}
		case 3212:
			result = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ConditionCharacterLevelNotEnough), p3);
			break;
		case 3108:
		{
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p2);
			empty = ((configDataWayPointEventInfo != null) ? ConfigDataUtils._0024Shb(configDataWayPointEventInfo.NameStrKey) : empty);
			result = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_RiftChapterUnlockConditionType_Scenario), empty);
			break;
		}
		case 3306:
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p2);
			empty = ((configDataRiftSectionInfo != null) ? ConfigDataUtils._0024Shb(configDataRiftSectionInfo.NameStrKey) : empty);
			StringTableId stringTableId = StringTableId.StringTableId_RiftChapterNormal;
			if (configDataRiftSectionInfo != null && configDataRiftSectionInfo.ChapterInfo != null)
			{
				if (configDataRiftSectionInfo.ChapterInfo.Hard == RiftChapterDifficult.RiftChapterDifficult_Hard)
				{
					stringTableId = StringTableId.StringTableId_RiftChapterHard;
				}
				else
				{
					stringTableId = ((configDataRiftSectionInfo.ChapterInfo.Hard == RiftChapterDifficult.RiftChapterDifficult_Difficult) ? StringTableId.StringTableId_RiftChapterDifficult : stringTableId);
				}
			}
			empty = empty + "·" + ConfigDataUtils._0024thb(stringTableId);
			result = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_RiftChapterUnlockConditionType_RiftScenario), empty);
			break;
		}
		case 5402:
		{
			ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(p2);
			empty = ((configDataOperationInCamp != null) ? ConfigDataUtils._0024Shb(configDataOperationInCamp.Title2StrKey) : empty);
			result = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ConditionCampDialogDontComplete), empty);
			break;
		}
		case 4605:
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p2);
			empty = ((configDataMissionInfo != null) ? ConfigDataUtils._0024Shb(configDataMissionInfo.TitleStrKey) : empty);
			result = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_RiftSectionUnlockConditionType_MissionAchievement), empty);
			break;
		}
		case 3400:
		case 4403:
		{
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(p2);
			empty = ((configDataBattleAchievementInfo != null) ? ConfigDataUtils._0024Shb(configDataBattleAchievementInfo.NameStrKey) : empty);
			result = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_RiftSectionUnlockConditionType_BattleAchievement), empty);
			break;
		}
		case 3302:
		{
			ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(p2);
			if (configDataRiftChapterInfo == null)
			{
				return ErrString;
			}
			StringTableId p4 = StringTableId.StringTableId_RiftChapterNormal;
			StringTableId p5 = StringTableId.StringTableId_RiftChapterNormal;
			if (configDataRiftChapterInfo != null)
			{
				p4 = ((configDataRiftChapterInfo.Hard == RiftChapterDifficult.RiftChapterDifficult_Hard) ? StringTableId.StringTableId_RiftChapterDifficult : StringTableId.StringTableId_RiftChapterHard);
				p5 = ((configDataRiftChapterInfo.Hard == RiftChapterDifficult.RiftChapterDifficult_Hard) ? StringTableId.StringTableId_RiftChapterHard : StringTableId.StringTableId_RiftChapterNormal);
			}
			result = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_RiftChapterUnlockConditionType_ChapterGradeCount), ConfigDataUtils._0024thb(p5), p3, ConfigDataUtils._0024thb(p4));
			break;
		}
		}
		return result;
	}
}
