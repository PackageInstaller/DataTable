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
	public static bool CheckOpen(bool p1 = false)
	{
		if (!IsGameFunctionOpen(p1))
		{
			return false;
		}
		if (!IsGMTOpen(p1))
		{
			return false;
		}
		if (!IsActivityOpen(p1))
		{
			return false;
		}
		return true;
	}

	public static bool IsGameFunctionOpen(bool p1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FeiHuaLing, p1))
		{
			return true;
		}
		Log("FeiHuaLing gameFunction not open! GameFunctionType_FeiHuaLing");
		return false;
	}

	public static bool IsGMTOpen(bool p1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_FeiHuaLing, p1))
		{
			Log("FeiHuaLing GMT not open. ClientFuncEntry_FeiHuaLing", p2: true);
			return false;
		}
		return true;
	}

	public static bool IsActivityOpen(bool p1)
	{
		return QuShuiLiuShangUIHelper.CheckAndHintEntryActivityOpenCommonLogic(GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_FeiHuaLing), p1);
	}

	public static IEnumerable<ConfigDataFeiHuaLingInfo> GetShowFeiHuaLingCfgs(LBFeiHuaLingOperationalActivity p1)
	{
		if (p1 == null)
		{
			return Enumerable.Empty<ConfigDataFeiHuaLingInfo>();
		}
		int activityId = p1._0024eke();
		return from configDataFeiHuaLingInfo in ConfigDataLoader.Instance.GetAllConfigDataFeiHuaLingInfo().Values
			where configDataFeiHuaLingInfo.RelatedActivityId == activityId
			orderby configDataFeiHuaLingInfo.OpenDay
			select configDataFeiHuaLingInfo;
	}

	public static int GetFeiHuaLingCurrDayNum(LBOperationalActivityBase p1)
	{
		int result = -1;
		if (p1 != null)
		{
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			DateTime dateTime = p1._0024Gke();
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
		if (!(gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_FeiHuaLing) is LBFeiHuaLingOperationalActivity p))
		{
			return false;
		}
		int feiHuaLingCurrDayNum = GetFeiHuaLingCurrDayNum(p);
		List<ConfigDataFeiHuaLingInfo> list = GetShowFeiHuaLingCfgs(p).ToList();
		for (int i = 0; i < list.Count; i++)
		{
			ConfigDataFeiHuaLingInfo configDataFeiHuaLingInfo = list.get_Item(i);
			if (configDataFeiHuaLingInfo.OpenDay > feiHuaLingCurrDayNum)
			{
				break;
			}
			int missionId = configDataFeiHuaLingInfo.MissionId;
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = gamePlayer._0024oyD(missionId);
			if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024ije())
			{
				return true;
			}
		}
		return false;
	}

	public static string RemoveRichTextTag(string p1)
	{
		return Regex.Replace(p1, "<(.[^>]*)>", string.Empty, RegexOptions.IgnoreCase);
	}

	public static string GetLocContent(this ConfigDataFeiHuaLingInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.ContentStrKey);
		}
		return string.Empty;
	}

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[FeiHuaLingUIHelper] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[FeiHuaLingUIHelper] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[FeiHuaLingUIHelper] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[FeiHuaLingUIHelper] {p1}");
	}
}
