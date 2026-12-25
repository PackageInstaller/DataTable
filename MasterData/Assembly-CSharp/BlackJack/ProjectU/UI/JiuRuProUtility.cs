using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class JiuRuProUtility
{
	private static int m_selectAffixRedPointIndex = 10;

	public static bool IsJiuRuProOpen(bool p1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_JiuRuPro, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_JiuRuPro);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_JiuruTower, p1))
		{
			result = false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_JiuRuPro);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			result = false;
		}
		JiuRuProEntryInfo jiuRuProEntryInfo = GameStaticVar.gamePlayer._0024ude();
		if (jiuRuProEntryInfo == null || jiuRuProEntryInfo.Config == null)
		{
			result = false;
		}
		return result;
	}

	public static bool IsLevelUnlock(int p1)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = GameStaticVar.gamePlayer._0024ude();
		return Mathf.Max(1, jiuRuProEntryInfo.TopLevel) >= p1;
	}

	public static void UpdateRedPoint()
	{
		if (!IsJiuRuProOpen())
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_JiuRuPro, 0);
			return;
		}
		if (GameStaticVar.gamePlayer._0024ude() == null)
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_JiuRuPro, 0);
			return;
		}
		IEnumerable<ILBGamePlayerProcessingMissionBase> enumerable = GameStaticVar.gamePlayer._0024nyD(MissionType.MissionType_JiuRuPro);
		bool flag = false;
		foreach (ILBGamePlayerProcessingMissionBase item in enumerable)
		{
			if (item._0024ije())
			{
				flag = true;
				break;
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_JiuRuPro_Mission, flag ? 1 : 0);
	}

	public static List<int> GetSelectedAffixList()
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = GameStaticVar.gamePlayer._0024ude();
		if (jiuRuProEntryInfo == null)
		{
			return new List<int>();
		}
		List<int> p = null;
		int p2 = jiuRuProEntryInfo.EntryId * 1000 + m_selectAffixRedPointIndex;
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_JiuRuPro, p2, out p);
		if (p == null)
		{
			return new List<int>();
		}
		return p;
	}

	public static void SetSelectedAffixList(List<int> p1)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = GameStaticVar.gamePlayer._0024ude();
		if (jiuRuProEntryInfo != null)
		{
			List<int> list = new List<int>();
			list.AddRange(p1);
			int p2 = jiuRuProEntryInfo.EntryId * 1000 + m_selectAffixRedPointIndex;
			GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_JiuRuPro, p2);
			GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_JiuRuPro, p2, list);
		}
	}
}
