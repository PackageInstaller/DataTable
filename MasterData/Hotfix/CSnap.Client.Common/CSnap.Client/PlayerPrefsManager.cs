using System;
using UnityEngine;

namespace CSnap.Client;

public static class PlayerPrefsManager
{
	public const string TodayNoTips_TreasureChest_Open = "TodayNoTips_TreasureChest_Open";

	public const string TodayNoTips_TreasureChest_Slot = "TodayNoTips_TreasureChest_Slot";

	public const string TodayNoTips_StoreSecConfirm = "TodayNoTips_StoreSecConfirm";

	public const string TodayNoTips_SignOutTips = "TodayNoTips_SignOutTips";

	public const string TodayNoTips_Language = "TodayNoTips_Language";

	public const string TodayNoTips_SetQualityLevel = "TodayNoTips_SetQualityLevel";

	public const string FriendMainWindow_DeleteFriend = "FriendMainWindow_DeleteFriend";

	public const string FriendMainWindow_RemoveBlank = "FriendMainWindow_RemoveBlank";

	public const string SettingCustomOperation_Notice = "SettingCustomOperation_Notice";

	public const string SettingDefaultButton_Notice = "SettingDefaultButton_Notice";

	public const string BattleExit_Notice = "BattleExit_Notice";

	public const string ShowBattleDetail = "ShowBattleDetail";

	public const string FacePictureShowInfo = "FacePictureShowInfo1";

	public const string FacePictureShowInfoToday = "FacePictureShowInfoToday";

	public const string FacePictureFuncTodayState = "FacePictureFuncTodayState1";

	public const string LotteryNewLook = "LotteryNewLook";

	public const string LotteryNewLookCollcet = "LotteryNewLookCollcet";

	public const string InfinityModeMain = "InfinityModeMain";

	public const string InfinitySkipMatch = "InfinitySkipMatch";

	public const string LotterySkipSFX = "LotterySkipSFX";

	public const string TaskGroupNewLook = "TaskGroupNewLook";

	public const string RoleDetailsFoldType = "RoleDetailsFoldType";

	public const string AddAiType = "AddAiType";

	public const string SubpackageModeDownTip = "SubpackageModeDownTip";

	public const string ActivityLocelShow = "TaskGroupNewLook1";

	public const string StoreVIPCardSubscribeRemindTip = "StoreVIPCardSubscribeRemindTip";

	public static void SetInt(string key)
	{
		SetInt(key, DateTime.Now.DayOfYear);
	}

	public static void SetInt(string key, int value)
	{
		PlayerPrefs.SetInt(key, value);
	}

	public static int GetInt(string key, int defValue)
	{
		return PlayerPrefs.GetInt(key, defValue);
	}

	public static void SetString(string key, string value)
	{
		PlayerPrefs.SetString(key, value);
	}

	public static string GetString(string key, string defValue)
	{
		return PlayerPrefs.GetString(key, defValue);
	}

	public static void SetTodayNoTips(string key)
	{
		int dayOfYear = Util.GetServerTime().DayOfYear;
		SetInt(key, dayOfYear);
	}

	public static bool IsTodayNoTips(string key)
	{
		int num = GetInt(key, -1);
		int dayOfYear = Util.GetServerTime().DayOfYear;
		if (num == dayOfYear)
		{
			return true;
		}
		return false;
	}
}
