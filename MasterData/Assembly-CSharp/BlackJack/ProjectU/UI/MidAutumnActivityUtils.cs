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

	public static bool IsActivityOpen(bool _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, _1))
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(GetActivityId());
		if (activityInfo == null || !activityInfo._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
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
			ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = (from configDataUnrealSeaSetting2 in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting().Values
				where configDataUnrealSeaSetting2.UI == UnrealSeaUI.UnrealSeaUI_ZhongQiu
				orderby configDataUnrealSeaSetting2.ID
				select configDataUnrealSeaSetting2).LastOrDefault();
			if (configDataUnrealSeaSetting != null)
			{
				s_activityID = configDataUnrealSeaSetting.ActivityID;
			}
		}
		return s_activityID;
	}

	public static ConfigDataUnrealSeaSetting GetSettingConfig(int _1)
	{
		ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(_1, out var value);
		return value;
	}

	public static List<ConfigDataUnrealSeaInfo> GetUnrealSeaConfigs(ConfigDataUnrealSeaSetting _1)
	{
		List<ConfigDataUnrealSeaInfo> list = new List<ConfigDataUnrealSeaInfo>();
		if (_1 != null)
		{
			int startID = _1.StartID;
			int endID = _1.EndID;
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

	public static int GetWebActivityId(MidAutumnActivityVersion _1)
	{
		return _1 switch
		{
			MidAutumnActivityVersion.OB19 => 221915, 
			MidAutumnActivityVersion.OB33 => 233317, 
			_ => -1, 
		};
	}

	public static bool OpenWebActivity(MidAutumnActivityVersion _1)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(GetWebActivityId(_1));
		if (activityInfo == null)
		{
			return false;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = activityInfo._0024ECe();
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

	public static void EnterMidAutomn(MidAutumnActivityVersion _1, int _1, UIIntent _1)
	{
		switch (_1)
		{
		case MidAutumnActivityVersion.OB19:
			CommonUITask.Instance.EnterMidAutomn(_1);
			break;
		case MidAutumnActivityVersion.OB33:
			MidAutumnActivityEntryUITask_OB33.StartUITask(_1);
			break;
		}
	}

	public static bool UpdateRedPoint(MidAutumnActivityVersion _1)
	{
		bool flag = IsActivityOpen(_1: false);
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_MIDAUTUMN_GAMECOPY, (flag && IsUnrealSeaShowRedPoint()) ? 1 : 0);
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_MIDAUTUMN_GAMEDICE, (flag && IsGameDiceShowRedPoint()) ? 1 : 0);
		if (_1 == MidAutumnActivityVersion.OB19)
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_MIDAUTUMN_EXCHANGESTORE, (flag && IsExchangeStoreShowRedPoint()) ? 1 : 0);
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_MIDAUTUMN_EXCHANGESTORE, 0);
		}
		if (_1 == MidAutumnActivityVersion.OB19)
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_MIDAUTUMN_GIFTPACKS, (flag && IsGiftPacksShowRedPoint()) ? 1 : 0);
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_MIDAUTUMN_GIFTPACKS, 0);
		}
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_MIDAUTUMN_WEBACTIVITY, (flag && IsWebActivityShowRedPoint(_1)) ? 1 : 0);
		return Singleton<RedPointSystem>.Instance._0024Mpb(RedPointSystem.E_UIList.E_MAIN_MIDAUTUMN) > 0;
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
		string text = Singleton<RedPointSystem>.Instance._0024opb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_SP);
		return Singleton<RedPointSystem>.Instance._0024mpb(text) > 0;
	}

	public static bool IsWebActivityShowRedPoint(MidAutumnActivityVersion _1)
	{
		return OperateActivityUIUtil.HaveRedPoint(OperateActivityUIUtil.GetActivityInfo(GetWebActivityId(_1)));
	}

	public static bool CanActivityGameFunOpen(GameFunctionType _1, bool _1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(_1, _1))
		{
			return false;
		}
		int num = 0;
		if (_1 == GameFunctionType.GameFunctionType_WebActivityJump)
		{
			num = GetWebActivityId(MidAutumnActivityVersion.OB33);
		}
		bool flag = UIUtility.CheckFunOtherCond(_1, num);
		if (!flag & _1)
		{
			if (_1 == GameFunctionType.GameFunctionType_WebActivityJump)
			{
				Debug.Log("[MidAutumnActivityUtils] WebActivity not open! " + num);
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
				return flag;
			}
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTravelLoc05);
		}
		return flag;
	}

	public static string GetLocBookTitle1(this ConfigDataZhongQiuUIComplement _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024kGb(_1.BookTitle1StrKey);
		}
		return string.Empty;
	}

	public static string GetLocBookTitle2(this ConfigDataZhongQiuUIComplement _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024kGb(_1.BookTitle2StrKey);
		}
		return string.Empty;
	}
}
