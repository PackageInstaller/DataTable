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
		bool flag = GameStaticVar.gamePlayer._0024lxD(MissionType.MissionType_CTriditionalStyle).Any((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) => iLBGamePlayerProcessingMissionBase._0024tHe());
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_CTriditionalStyle_Mission, flag ? 1 : 0);
	}

	public static List<int> SortLevels(Dictionary<int, int> _1)
	{
		List<int> list = new List<int>();
		int currentLevel = -1;
		foreach (int key in _1.Keys)
		{
			if (_1.get_Item(key) == 0)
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
			currentLevel = _1.FirstOrDefault((KeyValuePair<int, int> keyValuePair) => keyValuePair.Value == currentLevel).Key;
		}
		return list;
	}

	public static bool IsFuncOpen(bool _1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_CTriditionalStyle, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CTriditionalStyle);
			}
			result = false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_CTriditionalStyle);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024vIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			result = false;
		}
		return result;
	}

	public static UITaskBase StartUITask(UIIntent _1, int _1, Action _1 = null)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryExtInfo(_1) == null)
		{
			return CTriditionalStyleMainUITask.StartUITask(_1, _1, _1);
		}
		return CTriditionalStyleType2UITask.StartUITask(_1, _1, _1);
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
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_CTriditionalStyle);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return 0;
		}
		return ConfigDataCTriditionalStyleEntryInfo.GetEntryConfigByActivityId(iLBOperationalActivityBase._0024pIe()).ID;
	}

	public static int GetExtRankParam(int _1, int _1)
	{
		return CTriditionalStyleExtCompletedInfo._0024dFb(_1, _1);
	}

	public static string GetExtRankTab(int _1, int _1)
	{
		int extRankHeroCountFormParam = GetExtRankHeroCountFormParam(_1, _1);
		if (extRankHeroCountFormParam != 0)
		{
			return string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_CTriditionalStyleRankFormat), UIUtility.GetChineseNumbers(extRankHeroCountFormParam));
		}
		return ConfigDataUtils._0024nGb(StringTableId.StringTableId_CTriditionalStyleMixRankTip);
	}

	public static int GetExtRankHeroCountFormParam(int _1, int _1)
	{
		int _2 = 0;
		CTriditionalStyleExtCompletedInfo._0024DFb(_1, out _1, out _2);
		return _2;
	}
}
