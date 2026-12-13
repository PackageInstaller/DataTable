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

	public static bool IsJiuRuProOpen(bool _1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_JiuRuPro, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_JiuRuPro);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_JiuruTower, _1))
		{
			result = false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_JiuRuPro);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			result = false;
		}
		JiuRuProEntryInfo jiuRuProEntryInfo = GameStaticVar.gamePlayer._0024AxD();
		if (jiuRuProEntryInfo == null || jiuRuProEntryInfo.Config == null)
		{
			result = false;
		}
		return result;
	}

	public static bool IsLevelUnlock(int _1)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = GameStaticVar.gamePlayer._0024AxD();
		return Mathf.Max(1, jiuRuProEntryInfo.TopLevel) >= _1;
	}

	public static void UpdateRedPoint()
	{
		if (!IsJiuRuProOpen())
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_JiuRuPro, 0);
			return;
		}
		if (GameStaticVar.gamePlayer._0024AxD() == null)
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_JiuRuPro, 0);
			return;
		}
		IEnumerable<ILBGamePlayerProcessingMissionBase> enumerable = GameStaticVar.gamePlayer._0024TRD(MissionType.MissionType_JiuRuPro);
		bool flag = false;
		foreach (ILBGamePlayerProcessingMissionBase item in enumerable)
		{
			if (item._0024hBe())
			{
				flag = true;
				break;
			}
		}
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_JiuRuPro_Mission, flag ? 1 : 0);
	}

	public static List<int> GetSelectedAffixList()
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = GameStaticVar.gamePlayer._0024AxD();
		if (jiuRuProEntryInfo == null)
		{
			return new List<int>();
		}
		List<int>  = null;
		int num = jiuRuProEntryInfo.EntryId * 1000 + m_selectAffixRedPointIndex;
		GameStaticVar.gamePlayer._0024RUd(GameFunctionType.GameFunctionType_JiuRuPro, num, out );
		if ( == null)
		{
			return new List<int>();
		}
		return ;
	}

	public static void SetSelectedAffixList(List<int> _1)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = GameStaticVar.gamePlayer._0024AxD();
		if (jiuRuProEntryInfo != null)
		{
			List<int> list = new List<int>();
			list.AddRange(_1);
			int num = jiuRuProEntryInfo.EntryId * 1000 + m_selectAffixRedPointIndex;
			GameStaticVar.gamePlayer._0024rUd(GameFunctionType.GameFunctionType_JiuRuPro, num);
			GameStaticVar.gamePlayer._0024QUd(GameFunctionType.GameFunctionType_JiuRuPro, num, list);
		}
	}
}
