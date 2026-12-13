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

	public static void UpdateGlobalChasmInfo(Action<bool> _1 = null)
	{
		GetGlobalEventOfChasmInfoNetwork getGlobalEventOfChasmInfoNetwork = new GetGlobalEventOfChasmInfoNetwork();
		getGlobalEventOfChasmInfoNetwork.EventOnStop += (Task task) =>
		{
			GetGlobalEventOfChasmInfoNetwork getGlobalEventOfChasmInfoNetwork2 = task as GetGlobalEventOfChasmInfoNetwork;
			if (getGlobalEventOfChasmInfoNetwork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(getGlobalEventOfChasmInfoNetwork2.Result);
			}
			if (_1 != null)
			{
				_1(getGlobalEventOfChasmInfoNetwork2 != null && getGlobalEventOfChasmInfoNetwork2.Result == 0);
			}
		};
		getGlobalEventOfChasmInfoNetwork.Start();
	}

	public static IChasmNodeBase GetNodeInfo(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024wud() == null)
		{
			return null;
		}
		return projectUPlayerContext.GamePlayer._0024wud()._0024zhd(_1);
	}

	public static bool IsNodeComplete(int _1)
	{
		return GetNodeInfo(_1)?._0024Shd() ?? false;
	}

	public static bool CanNodeGetReward(int _1, out int _1)
	{
		_1 = 7801;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IChasmNodeBase nodeInfo = GetNodeInfo(_1);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || projectUPlayerContext.GamePlayer._0024wud() == null)
		{
			return false;
		}
		if (nodeInfo == null || !nodeInfo._0024uhd())
		{
			return false;
		}
		return projectUPlayerContext.GamePlayer._0024UND(projectUPlayerContext.GamePlayer._0024wud()._0024eHd(), _1, out _1);
	}

	public static ConfigDataItemInfo GetItemConfig()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024wud() == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataItemInfo(projectUPlayerContext.GamePlayer._0024wud()._0024BHd().ItemId);
	}

	public static IGlobalEventOfChasm GetChasm()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		return projectUPlayerContext.GamePlayer._0024wud();
	}

	public static ConfigDataChasmNodeInfo GetNodeConfig(ENChasmNodeType _1, int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024wud() == null || _1 < 0)
		{
			return null;
		}
		int num = projectUPlayerContext.GamePlayer._0024wud()._0024eHd();
		ConfigDataChasmClientInfo configDataChasmClientInfo = ConfigDataLoader.Instance.GetConfigDataChasmClientInfo(num);
		if (configDataChasmClientInfo == null)
		{
			return null;
		}
		int num2 = 0;
		switch (_1)
		{
		case ENChasmNodeType.Boss:
			num2 = ((configDataChasmClientInfo.BossNodes.Count > _1) ? configDataChasmClientInfo.BossNodes.get_Item(_1) : 0);
			break;
		case ENChasmNodeType.Dot:
			num2 = ((configDataChasmClientInfo.ProgressNodes.Count > _1) ? configDataChasmClientInfo.ProgressNodes.get_Item(_1) : 0);
			break;
		case ENChasmNodeType.Information:
			num2 = ((configDataChasmClientInfo.InformationNodes.Count > _1) ? configDataChasmClientInfo.InformationNodes.get_Item(_1) : 0);
			break;
		case ENChasmNodeType.SubMap:
			num2 = ((configDataChasmClientInfo.MapNodes.Count > _1) ? configDataChasmClientInfo.MapNodes.get_Item(_1) : 0);
			break;
		}
		return ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(num2);
	}

	public static string GetChasmNodeUnlockHint(ConfigDataChasmNodeInfo _1)
	{
		IGlobalEventOfChasm chasm = GetChasm();
		IChasmNodeBase nodeInfo = GetNodeInfo(_1?.ID ?? 0);
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) || chasm == null || _1 == null || _1.ChasmNodeOpenCond.Count <= 0)
		{
			return string.Empty;
		}
		int num = ((_1.ChasmNodeOpenCond.Count > 0) ? _1.ChasmNodeOpenCond.get_Item(0).P1 : 0);
		DateTime? dateTime = nodeInfo._0024Uhd();
		DateTime dateTime2 = (dateTime.HasValue ? dateTime.Value : DateTime.MaxValue);
		string text = ((num > 0 && num <= chasm._0024BHd().MaxPoint) ? string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ChasmScoreUnlock), num * 100 / chasm._0024BHd().MaxPoint) : string.Empty);
		return (nodeInfo != null && num > chasm._0024BHd().MaxPoint) ? string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ChasmTimeUnlock), UIUtility.TimeSpanToString3(dateTime2 - projectUPlayerContext.GetCurrServerTime(), "00:00:00")) : text;
	}

	public static bool IsOldRegionOpen()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IGlobalEventOfChasm chasm = GetChasm();
		DateTime dateTime = projectUPlayerContext?.GetCurrServerTime() ?? DateTime.Now;
		if (projectUPlayerContext == null || chasm == null)
		{
			return false;
		}
		return chasm._0024dHd(dateTime);
	}

	public static DateTime OldRegionOpenTime()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IGlobalEventOfChasm chasm = GetChasm();
		DateTime dateTime = projectUPlayerContext?.GetCurrServerTime() ?? DateTime.Now;
		DateTime? dateTime2 = ((chasm != null && projectUPlayerContext != null) ? chasm._0024DHd() : new DateTime?(dateTime));
		if (!dateTime2.HasValue)
		{
			return dateTime;
		}
		return dateTime2.Value;
	}

	public static bool CanOpen(bool _1 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (projectUPlayerContext.GamePlayer._0024wud() == null)
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(7801);
			}
			return false;
		}
		return !UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Chasm, _1);
	}

	public static bool NeedPlayMapOpenEffect(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		return !projectUPlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_Chasm, _1);
	}

	public static bool NeedpPlayMapAllOpenEffect()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		return !projectUPlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_Chasm, -1);
	}

	public static void SetMapOpenEffectRedPoint(int _1, bool _1 = false)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null, GamePlayer: var gamePlayer })
		{
			gamePlayer._0024Xzd(GameFunctionType.GameFunctionType_Chasm, _1 ? (-1) : _1);
		}
	}

	public static bool NeedPlayDialogEffect(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		return !projectUPlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_Chasm, _1);
	}

	public static void SetDialogEffectRedPoint(int _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.GamePlayer._0024Xzd(GameFunctionType.GameFunctionType_Chasm, _1);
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
		ConfigDataChasmClientInfo configDataChasmClientInfo = ConfigDataLoader.Instance.GetConfigDataChasmClientInfo(chasm._0024eHd());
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
		int  = 0;
		for (int i = 0; i < m_clientNodeIds.Count; i++)
		{
			if (CanNodeGetReward(m_clientNodeIds.get_Item(i), out ))
			{
				num++;
			}
		}
		int itemId = chasm._0024BHd().ItemId;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemId);
		int num2 = projectUPlayerContext.GamePlayer._0024Qtd(itemId, configDataItemInfo?.ItemType ?? ItemType.ItemType_Item);
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_CHASM_SUBITEM, num2);
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_CHASM, num + num2);
	}

	private static void RegistGuildNewRedPointListener()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && !m_haveRegistNtf)
		{
			m_haveRegistNtf = true;
			projectUPlayerContext.EventOnChasmNodeCompletedNtf += OnChasmNodeCompletedNtf;
		}
	}

	private static void OnChasmNodeCompletedNtf(int _1, int _1, bool _1)
	{
		_ = GameManager.Instance.PlayerContext;
		if (CanOpen(_1: false) && CampMapTask.IsActive)
		{
			UpdateRedPoint();
		}
	}
}
