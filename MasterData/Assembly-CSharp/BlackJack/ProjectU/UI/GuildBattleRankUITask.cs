using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildBattleRankUITask(string _1) : UITask(_1)
{
	private enum GuildBattleRankTab
	{
		GuildBattleScore,
		GuildActivity
	}

	private GuildBattleRankUIController m_mainCtrl;

	private GuildBattleRankTab m_curRankTab;

	private List<UserSummary> m_userSummaryList = new List<UserSummary>();

	private List<int> m_scoreList = new List<int>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GuildBattleRankUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/RankPrefab_ABS/CommonRankUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GuildBattleRankUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildBattleRankUIController"),
			m_ctrlName = "GuildBattleRankUIController"
		}
	};

	public static string TaskName = "GuildBattleRankUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1);
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		if (_1 is UIIntentCustom && _1 != null)
		{
			GuildNetworkUtil.UpdateGuildInfo(null, _1);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("CloseBtn", null);
			m_mainCtrl.EventOnPlayerItemClick -= OnRankingListItemClick;
			m_mainCtrl.EventOnTabToggleClick -= OnTabToggleClick;
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GuildBattleRankUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("CloseBtn", OnBackButtonClick);
			m_mainCtrl.EventOnPlayerItemClick += OnRankingListItemClick;
			m_mainCtrl.EventOnTabToggleClick += OnTabToggleClick;
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		CollectHeadIconRes(m_playerContext.GamePlayer._0024wiD(), list);
		foreach (UserSummary userSummary in m_userSummaryList)
		{
			CollectHeadIconRes(userSummary.HeadIcon, list);
		}
		return list;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_userSummaryList.Clear();
		m_scoreList.Clear();
		List<GuildMemberInfo> list = new List<GuildMemberInfo>(m_playerContext.GamePlayer._0024mxd()._0024BBC());
		switch (m_curRankTab)
		{
		case GuildBattleRankTab.GuildActivity:
			list.Sort((GuildMemberInfo guildMemberInfo2, GuildMemberInfo guildMemberInfo) => guildMemberInfo.ActivityPoint - guildMemberInfo2.ActivityPoint);
			break;
		case GuildBattleRankTab.GuildBattleScore:
			list.Sort((GuildMemberInfo guildMemberInfo2, GuildMemberInfo guildMemberInfo) => guildMemberInfo.GuildBattleSeasonScore - guildMemberInfo2.GuildBattleSeasonScore);
			break;
		}
		foreach (GuildMemberInfo item in list)
		{
			m_userSummaryList.Add(item.Summary);
			switch (m_curRankTab)
			{
			case GuildBattleRankTab.GuildActivity:
				m_scoreList.Add(item.ActivityPoint);
				break;
			case GuildBattleRankTab.GuildBattleScore:
				m_scoreList.Add(item.GuildBattleSeasonScore);
				break;
			default:
				m_scoreList.Add(0);
				break;
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.UpdateTabToggle(new List<string>
			{
				ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleScoreRankName),
				ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleActivityRankName)
			});
		}
		m_mainCtrl.UpdateRankingList(m_userSummaryList, m_scoreList);
		m_mainCtrl.UpdateTitle((m_curRankTab == GuildBattleRankTab.GuildActivity) ? StringTableId.StringTableId_GuildBattleActivityRanScorekName : StringTableId.StringTableId_GuildBattleScoreRankScoreName);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnRankingListItemClick(int _1)
	{
		Debug.Log("GuildBattleRankUITask.OnRankingListItemClick");
		UserSummary userSummary = ((m_userSummaryList.Count > _1) ? m_userSummaryList.get_Item(_1) : null);
		if (userSummary != null && GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && userSummary != null && !(userSummary.UserId == projectUPlayerContext.GamePlayer._0024ojD()))
		{
			PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(userSummary, Vector3.zero, PostionType.Left, m_currIntent);
			if (playerSimpleInfoUITask != null)
			{
				playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
				playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
			}
		}
	}

	private void OnTabToggleClick(int _1)
	{
		Debug.Log("GuildBattleRankUITask.OnTabToggleClick");
		m_curRankTab = (GuildBattleRankTab)_1;
		StartUpdatePipeLine();
	}

	private void PlayerSimpleInfoUITask_OnClose(PlayerSimpleInfoUITask _1)
	{
		if (_1 != null)
		{
			_1.EventOnClose -= PlayerSimpleInfoUITask_OnClose;
			_1.EventOnBusinessCard -= PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask _1, UserSummary _1)
	{
		PlayerCardUITask.GetBussinessCardAndStartUITask(m_currIntent, _1.UserId);
	}

	private void CollectHeadIconRes(long _1, List<string> _1)
	{
		_1.Add(UIUtility.GetHeadSmallIconNameByHeadIcon(_1));
		_1.Add(UIUtility.GetHeadRarityPathByHeadIcon(_1));
		_1.Add(UIUtility.GetPlayerHeadFrameName(HeadIconTools.GetHeadFrame(_1)));
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		m_curRankTab = GuildBattleRankTab.GuildBattleScore;
	}
}
