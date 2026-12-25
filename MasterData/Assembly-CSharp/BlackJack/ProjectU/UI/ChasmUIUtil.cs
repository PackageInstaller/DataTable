using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.Comp.Client;

namespace BlackJack.ProjectU.UI;

public static class ChasmUIUtil
{
	private static bool m_haveRegistNtf = false;

	private static List<int> m_clientNodeIds = new List<int>();

	public static void UpdateGlobalChasmInfo(Action<bool> p1 = null)
	{
		GetGlobalEventOfChasmInfoNetwork getGlobalEventOfChasmInfoNetwork = new GetGlobalEventOfChasmInfoNetwork();
		getGlobalEventOfChasmInfoNetwork.EventOnStop += (Task task) =>
		{
			GetGlobalEventOfChasmInfoNetwork getGlobalEventOfChasmInfoNetwork2 = task as GetGlobalEventOfChasmInfoNetwork;
			if (getGlobalEventOfChasmInfoNetwork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(getGlobalEventOfChasmInfoNetwork2.Result);
			}
			if (p1 != null)
			{
				p1(getGlobalEventOfChasmInfoNetwork2 != null && getGlobalEventOfChasmInfoNetwork2.Result == 0);
			}
		};
		getGlobalEventOfChasmInfoNetwork.Start();
	}

	public static IChasmNodeBase GetNodeInfo(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024yvd() == null)
		{
			return null;
		}
		return projectUPlayerContext.GamePlayer._0024yvd()._0024bId(p1);
	}

	public static bool IsNodeComplete(int p1)
	{
		return GetNodeInfo(p1)?._0024Uid() ?? false;
	}

	public static bool CanNodeGetReward(int p1, out int p2)
	{
		p2 = 7801;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IChasmNodeBase nodeInfo = GetNodeInfo(p1);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || projectUPlayerContext.GamePlayer._0024yvd() == null)
		{
			return false;
		}
		if (nodeInfo == null || !nodeInfo._0024wid())
		{
			return false;
		}
		return projectUPlayerContext.GamePlayer._0024WOD(projectUPlayerContext.GamePlayer._0024yvd()._0024gId(), p1, out p2);
	}

	public static ConfigDataItemInfo GetItemConfig()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024yvd() == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataItemInfo(projectUPlayerContext.GamePlayer._0024yvd()._0024DId().ItemId);
	}

	public static IGlobalEventOfChasm GetChasm()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		return projectUPlayerContext.GamePlayer._0024yvd();
	}

	public static ConfigDataChasmNodeInfo GetNodeConfig(ENChasmNodeType p1, int p2)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024yvd() == null || p2 < 0)
		{
			return null;
		}
		int p3 = projectUPlayerContext.GamePlayer._0024yvd()._0024gId();
		ConfigDataChasmClientInfo configDataChasmClientInfo = ConfigDataLoader.Instance.GetConfigDataChasmClientInfo(p3);
		if (configDataChasmClientInfo == null)
		{
			return null;
		}
		int p4 = 0;
		switch (p1)
		{
		case ENChasmNodeType.Boss:
			p4 = ((configDataChasmClientInfo.BossNodes.Count > p2) ? configDataChasmClientInfo.BossNodes.get_Item(p2) : 0);
			break;
		case ENChasmNodeType.Dot:
			p4 = ((configDataChasmClientInfo.ProgressNodes.Count > p2) ? configDataChasmClientInfo.ProgressNodes.get_Item(p2) : 0);
			break;
		case ENChasmNodeType.Information:
			p4 = ((configDataChasmClientInfo.InformationNodes.Count > p2) ? configDataChasmClientInfo.InformationNodes.get_Item(p2) : 0);
			break;
		case ENChasmNodeType.SubMap:
			p4 = ((configDataChasmClientInfo.MapNodes.Count > p2) ? configDataChasmClientInfo.MapNodes.get_Item(p2) : 0);
			break;
		}
		return ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(p4);
	}

	public static string GetChasmNodeUnlockHint(ConfigDataChasmNodeInfo p1)
	{
		IGlobalEventOfChasm chasm = GetChasm();
		IChasmNodeBase nodeInfo = GetNodeInfo(p1?.ID ?? 0);
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) || chasm == null || p1 == null || p1.ChasmNodeOpenCond.Count <= 0)
		{
			return string.Empty;
		}
		int num = ((p1.ChasmNodeOpenCond.Count > 0) ? p1.ChasmNodeOpenCond.get_Item(0).P1 : 0);
		DateTime? dateTime = nodeInfo._0024Wid();
		DateTime dateTime2 = (dateTime.HasValue ? dateTime.Value : DateTime.MaxValue);
		string text = ((num > 0 && num <= chasm._0024DId().MaxPoint) ? string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ChasmScoreUnlock), num * 100 / chasm._0024DId().MaxPoint) : string.Empty);
		return (nodeInfo != null && num > chasm._0024DId().MaxPoint) ? string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ChasmTimeUnlock), UIUtility.TimeSpanToString3(dateTime2 - projectUPlayerContext.GetCurrServerTime(), "00:00:00")) : text;
	}

	public static bool IsOldRegionOpen()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IGlobalEventOfChasm chasm = GetChasm();
		DateTime p = projectUPlayerContext?.GetCurrServerTime() ?? DateTime.Now;
		if (projectUPlayerContext == null || chasm == null)
		{
			return false;
		}
		return chasm._0024fId(p);
	}

	public static DateTime OldRegionOpenTime()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IGlobalEventOfChasm chasm = GetChasm();
		DateTime dateTime = projectUPlayerContext?.GetCurrServerTime() ?? DateTime.Now;
		DateTime? dateTime2 = ((chasm != null && projectUPlayerContext != null) ? chasm._0024FId() : new DateTime?(dateTime));
		if (!dateTime2.HasValue)
		{
			return dateTime;
		}
		return dateTime2.Value;
	}

	public static bool CanOpen(bool p1 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (projectUPlayerContext.GamePlayer._0024yvd() == null)
		{
			if (p1)
			{
				CommonUtility.ShowErrorCodeStringInfo(7801);
			}
			return false;
		}
		return !UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Chasm, p1);
	}

	public static bool NeedPlayMapOpenEffect(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		return !projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_Chasm, p1);
	}

	public static bool NeedpPlayMapAllOpenEffect()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		return !projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_Chasm, -1);
	}

	public static void SetMapOpenEffectRedPoint(int p1, bool p2 = false)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null, GamePlayer: var gamePlayer })
		{
			gamePlayer._0024ZaD(GameFunctionType.GameFunctionType_Chasm, p2 ? (-1) : p1);
		}
	}

	public static bool NeedPlayDialogEffect(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		return !projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_Chasm, p1);
	}

	public static void SetDialogEffectRedPoint(int p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_Chasm, p1);
		}
	}

	public static void UpdateRedPoint()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IGlobalEventOfChasm chasm = GetChasm();
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || chasm == null)
		{
			return;
		}
		m_clientNodeIds.Clear();
		ConfigDataChasmClientInfo configDataChasmClientInfo = ConfigDataLoader.Instance.GetConfigDataChasmClientInfo(chasm._0024gId());
		if (configDataChasmClientInfo == null)
		{
			return;
		}
		m_clientNodeIds.AddRange(configDataChasmClientInfo.BossNodes);
		m_clientNodeIds.AddRange(configDataChasmClientInfo.InformationNodes);
		if (IsOldRegionOpen())
		{
			foreach (int bossNode in configDataChasmClientInfo.BossNodes)
			{
				ConfigDataChasmNodeInfo configDataChasmNodeInfo = ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(bossNode);
				if (configDataChasmNodeInfo != null)
				{
					m_clientNodeIds.AddRange(configDataChasmNodeInfo.NodeParam);
				}
			}
		}
		foreach (int informationNode in configDataChasmClientInfo.InformationNodes)
		{
			ConfigDataChasmNodeInfo configDataChasmNodeInfo2 = ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(informationNode);
			if (configDataChasmNodeInfo2 != null)
			{
				m_clientNodeIds.AddRange(configDataChasmNodeInfo2.NodeParam);
			}
		}
		int num = 0;
		int p = 0;
		for (int i = 0; i < m_clientNodeIds.Count; i++)
		{
			if (CanNodeGetReward(m_clientNodeIds.get_Item(i), out p))
			{
				num++;
			}
		}
		int itemId = chasm._0024DId().ItemId;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemId);
		int num2 = projectUPlayerContext.GamePlayer._0024Sud(itemId, configDataItemInfo?.ItemType ?? ItemType.ItemType_Item);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_CHASM_SUBITEM, num2);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_CHASM, num + num2);
	}

	private static void RegistGuildNewRedPointListener()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && !m_haveRegistNtf)
		{
			m_haveRegistNtf = true;
			projectUPlayerContext.EventOnChasmNodeCompletedNtf += OnChasmNodeCompletedNtf;
		}
	}

	private static void OnChasmNodeCompletedNtf(int p1, int p2, bool p3)
	{
		_ = GameManager.Instance.PlayerContext;
		if (CanOpen(p1: false) && CampMapTask.IsActive)
		{
			UpdateRedPoint();
		}
	}
}
