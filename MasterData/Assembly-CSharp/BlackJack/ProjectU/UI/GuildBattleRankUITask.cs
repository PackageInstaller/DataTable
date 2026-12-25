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

public class GuildBattleRankUITask(string p1) : UITask(p1)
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

	public static void StartUITask(UIIntent p1, Action<bool> p2 = null, Action<bool> p3 = null)
	{
		UIIntentReturnable p4 = new UIIntentReturnable(p1, TaskName);
		UIManager.Instance.StartUITaskWithPrepare(p4, p2, p3: true, p3);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		if (p1 is UIIntentCustom && p2 != null)
		{
			GuildNetworkUtil.UpdateGuildInfo(null, p2);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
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

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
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
		CollectHeadIconRes(m_playerContext.GamePlayer._0024yjD(), list);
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
		List<GuildMemberInfo> list = new List<GuildMemberInfo>(m_playerContext.GamePlayer._0024oyd()._0024WcC());
		switch (m_curRankTab)
		{
		case GuildBattleRankTab.GuildActivity:
			list.Sort((GuildMemberInfo p1, GuildMemberInfo p2) => p2.ActivityPoint - p1.ActivityPoint);
			break;
		case GuildBattleRankTab.GuildBattleScore:
			list.Sort((GuildMemberInfo p1, GuildMemberInfo p2) => p2.GuildBattleSeasonScore - p1.GuildBattleSeasonScore);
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
				ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleScoreRankName),
				ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleActivityRankName)
			});
		}
		m_mainCtrl.UpdateRankingList(m_userSummaryList, m_scoreList);
		m_mainCtrl.UpdateTitle((m_curRankTab == GuildBattleRankTab.GuildActivity) ? StringTableId.StringTableId_GuildBattleActivityRanScorekName : StringTableId.StringTableId_GuildBattleScoreRankScoreName);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnRankingListItemClick(int p1)
	{
		Debug.Log("GuildBattleRankUITask.OnRankingListItemClick");
		UserSummary userSummary = ((m_userSummaryList.Count > p1) ? m_userSummaryList.get_Item(p1) : null);
		if (userSummary != null && GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && userSummary != null && !(userSummary.UserId == projectUPlayerContext.GamePlayer._0024qkD()))
		{
			PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(userSummary, Vector3.zero, PostionType.Left, m_currIntent);
			if (playerSimpleInfoUITask != null)
			{
				playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
				playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
			}
		}
	}

	private void OnTabToggleClick(int p1)
	{
		Debug.Log("GuildBattleRankUITask.OnTabToggleClick");
		m_curRankTab = (GuildBattleRankTab)p1;
		StartUpdatePipeLine();
	}

	private void PlayerSimpleInfoUITask_OnClose(PlayerSimpleInfoUITask p1)
	{
		if (p1 != null)
		{
			p1.EventOnClose -= PlayerSimpleInfoUITask_OnClose;
			p1.EventOnBusinessCard -= PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask p1, UserSummary p2)
	{
		PlayerCardUITask.GetBussinessCardAndStartUITask(m_currIntent, p2.UserId);
	}

	private void CollectHeadIconRes(long p1, List<string> p2)
	{
		p2.Add(UIUtility.GetHeadSmallIconNameByHeadIcon(p1));
		p2.Add(UIUtility.GetHeadRarityPathByHeadIcon(p1));
		p2.Add(UIUtility.GetPlayerHeadFrameName(HeadIconTools.GetHeadFrame(p1)));
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		m_curRankTab = GuildBattleRankTab.GuildBattleScore;
	}
}
