using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public static class ConditionDescribe
{
	public static readonly List<UnLockHintInfo> EmptyUnLockHintInfos = new List<UnLockHintInfo>();

	private static string ErrString => ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerNoConfig);

	public static bool IsConditionMatch(ConditionInfo _1, out int _1)
	{
		_1 = 0;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 == null || projectUPlayerContext == null)
		{
			return true;
		}
		return projectUPlayerContext.GamePlayer._0024ZpD(_1, out _1);
	}

	public static List<UnLockHintInfo> GetUnlockList(IEnumerable<ConditionInfo> _1)
	{
		List<UnLockHintInfo> emptyUnLockHintInfos = EmptyUnLockHintInfos;
		emptyUnLockHintInfos.Clear();
		if (_1 == null)
		{
			return emptyUnLockHintInfos;
		}
		int _2 = 0;
		foreach (ConditionInfo item in _1)
		{
			bool flag = IsConditionMatch(item, out _2);
			string stringFromCondition = GetStringFromCondition(item, _2);
			emptyUnLockHintInfos.Add(new UnLockHintInfo(stringFromCondition, flag));
		}
		return emptyUnLockHintInfos;
	}

	public static string GetStringFromCondition(ConditionInfo _1, int _1 = 0)
	{
		if (_1 == null)
		{
			return ErrString;
		}
		int num = _1;
		if (num == 0)
		{
			switch (_1.CondType)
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
		return GetStringFromErrorCode(num, _1.P1, _1.P2);
	}

	private static string GetStringFromErrorCode(int _1, int _1 = 0, int _1 = 0)
	{
		string result = ConfigDataUtils._0024NGb(_1);
		string empty = string.Empty;
		_ = string.Empty;
		switch (_1)
		{
		case 2006:
			result = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_RiftChapterUnlockConditionType_PlayerLevel), _1);
			break;
		case 3200:
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			empty = ((configDataCharacterInfo != null) ? ConfigDataUtils._0024MGb(configDataCharacterInfo.NameStrKey) : empty);
			result = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_RiftSectionUnlockConditionType_Character), empty);
			break;
		}
		case 3212:
			result = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ConditionCharacterLevelNotEnough), _1);
			break;
		case 3108:
		{
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
			empty = ((configDataWayPointEventInfo != null) ? ConfigDataUtils._0024MGb(configDataWayPointEventInfo.NameStrKey) : empty);
			result = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_RiftChapterUnlockConditionType_Scenario), empty);
			break;
		}
		case 3306:
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
			empty = ((configDataRiftSectionInfo != null) ? ConfigDataUtils._0024MGb(configDataRiftSectionInfo.NameStrKey) : empty);
			StringTableId stringTableId3 = StringTableId.StringTableId_RiftChapterNormal;
			if (configDataRiftSectionInfo != null && configDataRiftSectionInfo.ChapterInfo != null)
			{
				if (configDataRiftSectionInfo.ChapterInfo.Hard == RiftChapterDifficult.RiftChapterDifficult_Hard)
				{
					stringTableId3 = StringTableId.StringTableId_RiftChapterHard;
				}
				else
				{
					stringTableId3 = ((configDataRiftSectionInfo.ChapterInfo.Hard == RiftChapterDifficult.RiftChapterDifficult_Difficult) ? StringTableId.StringTableId_RiftChapterDifficult : stringTableId3);
				}
			}
			empty = empty + "·" + ConfigDataUtils._0024nGb(stringTableId3);
			result = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_RiftChapterUnlockConditionType_RiftScenario), empty);
			break;
		}
		case 5402:
		{
			ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(_1);
			empty = ((configDataOperationInCamp != null) ? ConfigDataUtils._0024MGb(configDataOperationInCamp.Title2StrKey) : empty);
			result = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ConditionCampDialogDontComplete), empty);
			break;
		}
		case 4605:
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
			empty = ((configDataMissionInfo != null) ? ConfigDataUtils._0024MGb(configDataMissionInfo.TitleStrKey) : empty);
			result = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_RiftSectionUnlockConditionType_MissionAchievement), empty);
			break;
		}
		case 3400:
		case 4403:
		{
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(_1);
			empty = ((configDataBattleAchievementInfo != null) ? ConfigDataUtils._0024MGb(configDataBattleAchievementInfo.NameStrKey) : empty);
			result = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_RiftSectionUnlockConditionType_BattleAchievement), empty);
			break;
		}
		case 3302:
		{
			ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(_1);
			if (configDataRiftChapterInfo == null)
			{
				return ErrString;
			}
			StringTableId stringTableId = StringTableId.StringTableId_RiftChapterNormal;
			StringTableId stringTableId2 = StringTableId.StringTableId_RiftChapterNormal;
			if (configDataRiftChapterInfo != null)
			{
				stringTableId = ((configDataRiftChapterInfo.Hard == RiftChapterDifficult.RiftChapterDifficult_Hard) ? StringTableId.StringTableId_RiftChapterDifficult : StringTableId.StringTableId_RiftChapterHard);
				stringTableId2 = ((configDataRiftChapterInfo.Hard == RiftChapterDifficult.RiftChapterDifficult_Hard) ? StringTableId.StringTableId_RiftChapterHard : StringTableId.StringTableId_RiftChapterNormal);
			}
			result = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_RiftChapterUnlockConditionType_ChapterGradeCount), ConfigDataUtils._0024nGb(stringTableId2), _1, ConfigDataUtils._0024nGb(stringTableId));
			break;
		}
		}
		return result;
	}
}
