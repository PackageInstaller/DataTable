using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class FeiHuaLingUIHelper
{
	public static bool CheckOpen(bool _1 = false)
	{
		if (!IsGameFunctionOpen(_1))
		{
			return false;
		}
		if (!IsGMTOpen(_1))
		{
			return false;
		}
		if (!IsActivityOpen(_1))
		{
			return false;
		}
		return true;
	}

	public static bool IsGameFunctionOpen(bool _1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FeiHuaLing, _1))
		{
			return true;
		}
		Log("FeiHuaLing gameFunction not open! GameFunctionType_FeiHuaLing");
		return false;
	}

	public static bool IsGMTOpen(bool _1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_FeiHuaLing, _1))
		{
			Log("FeiHuaLing GMT not open. ClientFuncEntry_FeiHuaLing", _1: true);
			return false;
		}
		return true;
	}

	public static bool IsActivityOpen(bool _1)
	{
		return QuShuiLiuShangUIHelper.CheckAndHintEntryActivityOpenCommonLogic(GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_FeiHuaLing), _1);
	}

	public static IEnumerable<ConfigDataFeiHuaLingInfo> GetShowFeiHuaLingCfgs(LBFeiHuaLingOperationalActivity _1)
	{
		if (_1 == null)
		{
			return Enumerable.Empty<ConfigDataFeiHuaLingInfo>();
		}
		int activityId = _1._0024dCe();
		return from configDataFeiHuaLingInfo in ConfigDataLoader.Instance.GetAllConfigDataFeiHuaLingInfo().Values
			where configDataFeiHuaLingInfo.RelatedActivityId == activityId
			orderby configDataFeiHuaLingInfo.OpenDay
			select configDataFeiHuaLingInfo;
	}

	public static int GetFeiHuaLingCurrDayNum(LBOperationalActivityBase _1)
	{
		int result = -1;
		if (_1 != null)
		{
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			DateTime dateTime = _1._0024FCe();
			result = (currServerTime - dateTime).Days;
		}
		return result;
	}

	public static bool HasRedPoint()
	{
		if (!CheckOpen())
		{
			return false;
		}
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (!(gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_FeiHuaLing) is LBFeiHuaLingOperationalActivity lBFeiHuaLingOperationalActivity))
		{
			return false;
		}
		int feiHuaLingCurrDayNum = GetFeiHuaLingCurrDayNum(lBFeiHuaLingOperationalActivity);
		List<ConfigDataFeiHuaLingInfo> list = GetShowFeiHuaLingCfgs(lBFeiHuaLingOperationalActivity).ToList();
		for (int i = 0; i < list.Count; i++)
		{
			ConfigDataFeiHuaLingInfo configDataFeiHuaLingInfo = list.get_Item(i);
			if (configDataFeiHuaLingInfo.OpenDay > feiHuaLingCurrDayNum)
			{
				break;
			}
			int missionId = configDataFeiHuaLingInfo.MissionId;
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = gamePlayer._0024URD(missionId);
			if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024hBe())
			{
				return true;
			}
		}
		return false;
	}

	public static string RemoveRichTextTag(string _1)
	{
		return Regex.Replace(_1, "<(.[^>]*)>", string.Empty, RegexOptions.IgnoreCase);
	}

	public static string GetLocContent(this ConfigDataFeiHuaLingInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024kGb(_1.ContentStrKey);
		}
		return string.Empty;
	}

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[FeiHuaLingUIHelper] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[FeiHuaLingUIHelper] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[FeiHuaLingUIHelper] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[FeiHuaLingUIHelper] {_1}");
	}
}
