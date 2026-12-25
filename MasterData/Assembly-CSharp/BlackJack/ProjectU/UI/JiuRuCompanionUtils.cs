using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class JiuRuCompanionUtils
{
	public static bool IsOpen(bool p1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_JiuruCompanion, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_JiuruCompanion);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_JiuRuCompanion, p1))
		{
			result = false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_JiuruCompanion);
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

	public static List<ConfigDataJiuruCompanionDifficultyInfo> GetGradeDifficultyInfoList(int p1)
	{
		List<ConfigDataJiuruCompanionDifficultyInfo> list = new List<ConfigDataJiuruCompanionDifficultyInfo>();
		foreach (KeyValuePair<int, ConfigDataJiuruCompanionDifficultyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataJiuruCompanionDifficultyInfo())
		{
			if (item.Value.GradeId == p1)
			{
				list.Add(item.Value);
			}
		}
		list.Sort((ConfigDataJiuruCompanionDifficultyInfo configDataJiuruCompanionDifficultyInfo, ConfigDataJiuruCompanionDifficultyInfo configDataJiuruCompanionDifficultyInfo2) => configDataJiuruCompanionDifficultyInfo.Level - configDataJiuruCompanionDifficultyInfo2.Level);
		return list;
	}

	public static List<int> GetVisibleAffixIdList(List<int> p1)
	{
		List<int> list = new List<int>();
		foreach (int item in p1)
		{
			ConfigDataJiuruCompanionAffixInfo configDataJiuruCompanionAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionAffixInfo(item);
			if (configDataJiuruCompanionAffixInfo != null && configDataJiuruCompanionAffixInfo.ParamList != null && configDataJiuruCompanionAffixInfo.ParamList.Count > 0 && configDataJiuruCompanionAffixInfo.Visible)
			{
				list.Add(item);
			}
		}
		return list;
	}
}
