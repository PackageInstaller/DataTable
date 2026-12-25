using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleUtil
{
	public static void UpdateRedPoint()
	{
		bool flag = GameStaticVar.gamePlayer._0024nyD(MissionType.MissionType_CTriditionalStyle).Any((ILBGamePlayerProcessingMissionBase p1) => p1._0024ije());
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_CTriditionalStyle_Mission, flag ? 1 : 0);
	}

	public static List<int> SortLevels(Dictionary<int, int> p1)
	{
		List<int> list = new List<int>();
		int currentLevel = -1;
		foreach (int key in p1.Keys)
		{
			if (p1.get_Item(key) == 0)
			{
				currentLevel = key;
				break;
			}
		}
		if (currentLevel == -1)
		{
			return list;
		}
		while (currentLevel > 0)
		{
			list.Add(currentLevel);
			currentLevel = p1.FirstOrDefault((KeyValuePair<int, int> keyValuePair) => keyValuePair.Value == currentLevel).Key;
		}
		return list;
	}

	public static bool IsFuncOpen(bool p1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_CTriditionalStyle, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CTriditionalStyle);
			}
			result = false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_CTriditionalStyle);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			result = false;
		}
		return result;
	}

	public static UITaskBase StartUITask(UIIntent p1, int p2, Action p3 = null)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryExtInfo(p2) == null)
		{
			return CTriditionalStyleMainUITask.StartUITask(p1, p2, p3);
		}
		return CTriditionalStyleType2UITask.StartUITask(p1, p2, p3);
	}

	public static void StartBufExplainUITask()
	{
		int curEntryId = GetCurEntryId();
		if (ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryExtInfo(curEntryId) == null)
		{
			BattleCTriditionalStyleBufExplainUITask.StartTask();
		}
		else
		{
			CTriditionalStyleType2BufExplainUITask.StartUITask(curEntryId);
		}
	}

	public static int GetCurEntryId()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_CTriditionalStyle);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return 0;
		}
		return ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(iLBOperationalActivityBase._0024eke()).ID;
	}

	public static int GetExtRankParam(int p1, int p2)
	{
		return CTriditionalStyleExtCompletedInfo._0024jgb(p1, p2);
	}

	public static string GetExtRankTab(int p1, int p2)
	{
		int extRankHeroCountFormParam = GetExtRankHeroCountFormParam(p1, p2);
		if (extRankHeroCountFormParam != 0)
		{
			return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_CTriditionalStyleRankFormat), UIUtility.GetChineseNumbers(extRankHeroCountFormParam));
		}
		return ConfigDataUtils._0024thb(StringTableId.StringTableId_CTriditionalStyleMixRankTip);
	}

	public static int GetExtRankHeroCountFormParam(int p1, int p2)
	{
		int p3 = 0;
		CTriditionalStyleExtCompletedInfo._0024Jgb(p2, out p1, out p3);
		return p3;
	}
}
