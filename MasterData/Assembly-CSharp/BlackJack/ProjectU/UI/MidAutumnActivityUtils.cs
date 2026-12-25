using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class MidAutumnActivityUtils
{
	private static int s_activityID;

	public static bool IsActivityOpen(bool p1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, p1))
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(GetActivityId());
		if (activityInfo == null || !activityInfo._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static int GetActivityId()
	{
		if (s_activityID == 0)
		{
			ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = (from p1 in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting().Values
				where p1.UI == UnrealSeaUI.UnrealSeaUI_ZhongQiu
				orderby p1.ID
				select p1).LastOrDefault();
			if (configDataUnrealSeaSetting != null)
			{
				s_activityID = configDataUnrealSeaSetting.ActivityID;
			}
		}
		return s_activityID;
	}

	public static ConfigDataUnrealSeaSetting GetSettingConfig(int p1)
	{
		ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(p1, out var value);
		return value;
	}

	public static List<ConfigDataUnrealSeaInfo> GetUnrealSeaConfigs(ConfigDataUnrealSeaSetting p1)
	{
		List<ConfigDataUnrealSeaInfo> list = new List<ConfigDataUnrealSeaInfo>();
		if (p1 != null)
		{
			int startID = p1.StartID;
			int endID = p1.EndID;
			for (int i = startID; i <= endID; i++)
			{
				ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i);
				if (configDataUnrealSeaInfo != null)
				{
					list.Add(configDataUnrealSeaInfo);
				}
			}
		}
		return list;
	}

	public static int GetWebActivityId(MidAutumnActivityVersion p1)
	{
		return p1 switch
		{
			MidAutumnActivityVersion.OB19 => 221915, 
			MidAutumnActivityVersion.OB33 => 233317, 
			_ => -1, 
		};
	}

	public static bool OpenWebActivity(MidAutumnActivityVersion p1)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(GetWebActivityId(p1));
		if (activityInfo == null)
		{
			return false;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = activityInfo._0024Fke();
		WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
		windowJumpIntent.PushParam("activity");
		if (configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
		{
			windowJumpIntent.PushParam(configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1.ToString());
		}
		WindowJump.JumpTo(WindowJump.JumpType.WebAction, windowJumpIntent);
		OperateActivityUIUtil.SetRedPoint(activityInfo);
		return true;
	}

	public static void EnterMidAutomn(MidAutumnActivityVersion p1, int p2, UIIntent p3)
	{
		switch (p1)
		{
		case MidAutumnActivityVersion.OB19:
			CommonUITask.Instance.EnterMidAutomn(p2);
			break;
		case MidAutumnActivityVersion.OB33:
			MidAutumnActivityEntryUITask_OB33.StartUITask(p3);
			break;
		}
	}

	public static bool UpdateRedPoint(MidAutumnActivityVersion p1)
	{
		bool flag = IsActivityOpen(p1: false);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_MIDAUTUMN_GAMECOPY, (flag && IsUnrealSeaShowRedPoint()) ? 1 : 0);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_MIDAUTUMN_GAMEDICE, (flag && IsGameDiceShowRedPoint()) ? 1 : 0);
		if (p1 == MidAutumnActivityVersion.OB19)
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_MIDAUTUMN_EXCHANGESTORE, (flag && IsExchangeStoreShowRedPoint()) ? 1 : 0);
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_MIDAUTUMN_EXCHANGESTORE, 0);
		}
		if (p1 == MidAutumnActivityVersion.OB19)
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_MIDAUTUMN_GIFTPACKS, (flag && IsGiftPacksShowRedPoint()) ? 1 : 0);
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_MIDAUTUMN_GIFTPACKS, 0);
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_MIDAUTUMN_WEBACTIVITY, (flag && IsWebActivityShowRedPoint(p1)) ? 1 : 0);
		return Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_MIDAUTUMN) > 0;
	}

	public static bool IsUnrealSeaShowRedPoint()
	{
		return UnRealSeaManualUITask.HasCanStartLevel(GetActivityId());
	}

	public static bool IsGameDiceShowRedPoint()
	{
		if (RotaryTableUtils.CanEnterDice())
		{
			return RotaryTableUtils.CanBuyExchangeItem();
		}
		return false;
	}

	public static bool IsExchangeStoreShowRedPoint()
	{
		return StrangeMazeUtil.HasExchangeNewGood(GetActivityId());
	}

	public static bool IsGiftPacksShowRedPoint()
	{
		string p = Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_SP);
		return Singleton<RedPointSystem>.Instance._0024xPb(p) > 0;
	}

	public static bool IsWebActivityShowRedPoint(MidAutumnActivityVersion p1)
	{
		return OperateActivityUIUtil.HaveRedPoint(OperateActivityUIUtil.GetActivityInfo(GetWebActivityId(p1)));
	}

	public static bool CanActivityGameFunOpen(GameFunctionType p1, bool p2 = false)
	{
		if (!UIUtility.CheckFunctionOpen(p1, p2))
		{
			return false;
		}
		int p3 = 0;
		if (p1 == GameFunctionType.GameFunctionType_WebActivityJump)
		{
			p3 = GetWebActivityId(MidAutumnActivityVersion.OB33);
		}
		bool flag = UIUtility.CheckFunOtherCond(p1, p3);
		if (!flag & p2)
		{
			if (p1 == GameFunctionType.GameFunctionType_WebActivityJump)
			{
				Debug.Log("[MidAutumnActivityUtils] WebActivity not open! " + p3);
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
				return flag;
			}
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTravelLoc05);
		}
		return flag;
	}

	public static string GetLocBookTitle1(this ConfigDataZhongQiuUIComplement p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.BookTitle1StrKey);
		}
		return string.Empty;
	}

	public static string GetLocBookTitle2(this ConfigDataZhongQiuUIComplement p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.BookTitle2StrKey);
		}
		return string.Empty;
	}
}
