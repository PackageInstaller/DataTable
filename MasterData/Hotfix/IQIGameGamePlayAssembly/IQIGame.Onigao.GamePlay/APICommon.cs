using System.Globalization;
using CfgTable;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class APICommon
{
	public const int NoticeCid_ItemNotEnough = 20010;

	public const int NoticeCid_UpPreNeed = 11000;

	public const int NoticeCid_NoSDK = 11;

	public const int NoticeCid_GetItems = 6;

	public const int NoticeCid_Teleport = 500001;

	public const int NoticeCid_CheckPointNotActive = 500013;

	public const int NoticeCid_SameRegionTrace = 500015;

	public const int NoticeCid_DifferentRegionTrace = 500016;

	public const int NoticeCid_QuestTrackReplaced = 20141;

	public const int NoticeCid_HeroLevelUpCostNotEnough = 20086;

	public const int NoticeCid_SubmitItemNotEnough = 500011;

	public const int NoticeCid_CommonCostItem = 8;

	public const int NoticeCid_Birthday = 20105;

	public const int NoticeCid_TimeSettingForbiddenInLevel = 500017;

	public const int NoticeCid_TimeIsLockedByQuest = 20113;

	public const int NoticeCid_CannotChangeCaptainOnElevator = 500018;

	public const int NoticeCid_EnergyMaxNum = 20083;

	public const int NoticeCid_EnergyNoneExchangeCount = 20117;

	public const int NoticeCid_RollingNotice = 2;

	public const int NoticeCid_EneryIsReachStoragelimit = 20133;

	public const int NoticeCid_PetStrengtheningSuccess = 20139;

	public const int NoticeCid_ChangeTimerSuccess = 20140;

	public const int NoticeCid_ResetQuest = 20143;

	public const int NoticeCid_TeleWhenCanFailQuestProcessing = 20144;

	public const int NoticeCid_NoDatingCount = 20145;

	public const int NoticeCid_ChangeUseFormation = 20146;

	public const int NoticeCid_UICannotOperateCauseLvOccupation = 500020;

	public const int FloatNoticeMaxShow = 6;

	public const int FloatNoticeMoveY = 240;

	public const float FloatNoticeMoveDuration = 1f;

	public const float FloatNoticeShowInterval = 0.4f;

	public const float FloatItemScaleAnimDuration = 0.25f;

	public const float FloatItemExistTime = 1.5f;

	public const float FloatItemMaxShowNum = 6f;

	public const int HeroDefautMaxStar = 5;

	public const int RewardDefaultSpacing = 2;

	public const int CostDefaultSpacing = 2;

	public const int ElevatorFixedAnimStateId = 40110;

	public const float EntitySoundEfxVolumeOnUIOpen = 0.05f;

	public const float MainCityPlayerViewRadius = 30f;

	public static Color ItemEnoughColor = Color.black;

	public static Color ItemNotEnoughColor = Color.red;

	public const string DaySwitchVideo = "ChangeTIme/Day";

	public const string NightSwitchVideo = "ChangeTIme/Night";

	public static readonly UIBusinessType[] RemainWindowTypeOnHome = new UIBusinessType[2]
	{
		UIBusinessType.SceneHUD,
		UIBusinessType.SystemLevelUI
	};

	public static string GetVideoSkipCountdownText(int seconds)
	{
		return $"{seconds}秒后可以跳过";
	}

	public static string GetMaxLabel()
	{
		return "Max";
	}

	public static string GetItemUseTipTitle()
	{
		return UIAPI.GetText(1000004);
	}

	public static string GetLevelLabelEN()
	{
		return "Lv.";
	}

	public static string GetLvStrEN(int level)
	{
		return $"Lv.{level}";
	}

	public static string GetLvStrZH(int level)
	{
		return string.Format(UIAPI.GetText(1000005), level);
	}

	public static string GetBuffTimeDescription()
	{
		return UIAPI.GetText(1000006);
	}

	public static string GetDropdownEmptyText()
	{
		return UIAPI.GetText(1000007);
	}

	public static string MillisSecondsToDH(long millisSeconds)
	{
		return SecondsToDH((int)(millisSeconds / 1000));
	}

	public static string SecondsToDH(int seconds)
	{
		if (seconds <= 0)
		{
			return string.Empty;
		}
		int num = seconds / 3600;
		int num2 = num / 24;
		int num3 = num % 24;
		return string.Format(UIAPI.GetText(1000008), num2, num3);
	}

	public static string GetDayHoursOrHourMinuteSeconds(int remainingSeconds)
	{
		if (remainingSeconds <= 0)
		{
			return string.Empty;
		}
		int num = remainingSeconds / 86400;
		if (num > 0)
		{
			int num2 = remainingSeconds % 86400 / 3600;
			return string.Format(UIAPI.GetText(1000008), num, num2);
		}
		return SecondsToHMS2(remainingSeconds);
	}

	public static string SecondsToHMS(int seconds)
	{
		if (seconds <= 0)
		{
			return "-";
		}
		int num = seconds / 3600;
		int num2 = seconds % 3600 / 60;
		int num3 = seconds % 60;
		string text = ((num > 0) ? string.Format(UIAPI.GetText(1000009), num) : string.Empty);
		string text2 = ((num2 > 0) ? string.Format(UIAPI.GetText(1000010), num2) : string.Empty);
		string text3 = string.Format(UIAPI.GetText(1000011), num3);
		return text + text2 + text3;
	}

	public static string SecondsToHMS2(int remainingSeconds)
	{
		int num = remainingSeconds / 3600;
		int num2 = remainingSeconds % 3600 / 60;
		int num3 = remainingSeconds % 60;
		return $"{num:00}:{num2:00}:{num3:00}";
	}

	public static string SecondsToMS2(int remainingSeconds)
	{
		int num = remainingSeconds % 3600 / 60;
		int num2 = remainingSeconds % 60;
		return $"{num:00}:{num2:00}";
	}

	public static string GetOrderName(int index)
	{
		if (index != 0)
		{
			return UIAPI.GetText(1000013);
		}
		return UIAPI.GetText(1000012);
	}

	public static string GetEntityViewRangePrefab()
	{
		return "Res/03_Prefabs/Effect/LevelEntity_Effect/ViewRange.prefab";
	}

	public static string GetEntityDirPrefab()
	{
		return "Res/03_Prefabs/Effect/LevelEntity_Effect/Direction.prefab";
	}

	public static string GetSkinTypeName(int type)
	{
		return type switch
		{
			1 => UIAPI.GetText(1000014), 
			2 => "CG", 
			3 => UIAPI.GetText(1000015), 
			4 => UIAPI.GetText(1000016), 
			5 => UIAPI.GetText(1000017), 
			0 => UIAPI.GetText(1000018), 
			_ => null, 
		};
	}

	public static string GetSkinTypeBackgroundPath(SkinType skinType)
	{
		return skinType switch
		{
			SkinType.Normal => "Res/05_Images/Sprite/ComImage/ComDressType_01.png", 
			SkinType.Theme => "Res/05_Images/Sprite/ComImage/ComDressType_02.png", 
			SkinType.Vow => "Res/05_Images/Sprite/ComImage/ComDressType_03.png", 
			SkinType.Whisper => "Res/05_Images/Sprite/ComImage/ComDressType_04.png", 
			SkinType.Fashion => "Res/05_Images/Sprite/ComImage/ComDressType_05.png", 
			_ => "Res/05_Images/Sprite/UIKanbanMusume/UIKanbanMusume_02.png", 
		};
	}

	public static Color GetSkinTypeTextColor(SkinType skinType)
	{
		return skinType switch
		{
			SkinType.Normal => Color.white, 
			SkinType.Theme => Color.white, 
			SkinType.Vow => new Color(239f / 256f, 145f / 256f, 177f / 256f), 
			SkinType.Whisper => Color.white, 
			SkinType.Fashion => Color.white, 
			_ => Color.white, 
		};
	}

	public static int GetEntityQuestMark(EntityHeadQuestMarkType markType, QuestType questCfgType)
	{
		return ((int)questCfgType) switch
		{
			1 => markType switch
			{
				EntityHeadQuestMarkType.Target => 100047, 
				EntityHeadQuestMarkType.Provider => 100046, 
				_ => 0, 
			}, 
			2 => markType switch
			{
				EntityHeadQuestMarkType.Target => 100048, 
				EntityHeadQuestMarkType.Provider => 100046, 
				_ => 0, 
			}, 
			_ => 0, 
		};
	}

	public static int GetBindPointByAccessoriesType(AccessoryType type)
	{
		return type switch
		{
			AccessoryType.Head => 1, 
			AccessoryType.Face => 2, 
			AccessoryType.Back => 3, 
			_ => 0, 
		};
	}

	public static bool ItemCanBuy(int itemCid)
	{
		if (itemCid == 4 || itemCid == 101 || itemCid == 102)
		{
			return true;
		}
		return false;
	}

	public static string GetAssetBarItemNumText(int itemNum)
	{
		if (itemNum >= 1000000)
		{
			string arg = ((double)itemNum / 1000000.0).ToString("F2", CultureInfo.InvariantCulture);
			return string.Format(UIAPI.GetText(1000242), arg);
		}
		if (itemNum >= 1000)
		{
			string arg2 = ((double)itemNum / 1000.0).ToString("F2", CultureInfo.InvariantCulture);
			return string.Format(UIAPI.GetText(1000019), arg2);
		}
		return itemNum.ToString();
	}

	public static int GetButtonAudioId(ButtonAudioType type)
	{
		return type switch
		{
			ButtonAudioType.Main => 600001, 
			ButtonAudioType.Sub => 600002, 
			ButtonAudioType.Common => 600003, 
			ButtonAudioType.Tab => 600004, 
			ButtonAudioType.Close => 600005, 
			ButtonAudioType.Return => 600006, 
			_ => 0, 
		};
	}

	public static string GetCommonForamtionPower(int fightPower, int recommendedPower)
	{
		string arg = "#FF4444";
		if (fightPower >= recommendedPower)
		{
			arg = "#2FFB10";
		}
		return $"<color={arg}>{fightPower}</color>";
	}

	public static Color ConvertHexRGB2Color(int hexRgb)
	{
		int num = (hexRgb >> 16) & 0xFF;
		int num2 = (hexRgb >> 8) & 0xFF;
		int num3 = hexRgb & 0xFF;
		return new Color((float)num / 256f, (float)num2 / 256f, (float)num3 / 256f);
	}

	public static string GetItemQuestCornerMark(QuestType questType)
	{
		return questType switch
		{
			QuestType.Main => "Res/05_Images/Sprite/ComImage/Item_CornerMark_01.png", 
			QuestType.Side => "Res/05_Images/Sprite/ComImage/Item_CornerMark_02.png", 
			_ => string.Empty, 
		};
	}
}
