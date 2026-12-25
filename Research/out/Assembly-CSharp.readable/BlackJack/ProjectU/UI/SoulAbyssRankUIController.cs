using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssRankUIController : AbyssChallengeRankingListUIController
{
	private SoulAbyssLevelPassInfoController m_LevelPassInfoCtrl;

	protected GameObjectPool<SoulAbyssRankLevelToggleCtrl> m_ToggleBtnPool = new GameObjectPool<SoulAbyssRankLevelToggleCtrl>();

	protected List<SoulAbyssRankLevelToggleCtrl> m_toggleList = new List<SoulAbyssRankLevelToggleCtrl>();

	private RankingListPlayerInfo m_showingPlayerInfo;

	private AbyssChallengeRankTabItemController m_newRankTabCtrl;

	private GameObjectPool<AbyssChallengeRankTabItemController> m_oldRankTabPool = new GameObjectPool<AbyssChallengeRankTabItemController>();

	[AutoBind("./Margin/ToggleScrollRect/ViewPort/ToggleGroup/BattleToggle/Group/ToggleItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankToggleGroup;

	[AutoBind("./Margin/ToggleScrollRect/ViewPort/ToggleGroup/BattleToggle/Group/ToggleItem/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankToggleItem;

	[AutoBind("./SelfRankPanel/Item/Prefab/Item/TextState/MagnifierButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_selfStrongCharBtn;

	[AutoBind("./AbyssTip", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelPassInfo;

	[AutoBind("./Detail/Rank/TabGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankTabRoot;

	[AutoBind("./Detail/Rank/TabGroup/CurrentTab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_newTabObj;

	[AutoBind("./Detail/Rank/TabGroup/HistoryTab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_oldTabObj;

	public event Action ActionOnBackBtnClick;

	public event Action<int> ActionOnRankLevelChange;

	public event Action<string, int> ActionOnPassHeroIconClick;

	public event Action<int> ActionOnPlayerItemClick;

	public event Action<RankingListPlayerInfo> ActionOnQueryLevelPassInfo;

	public event Action<RankingListType> ActionOnRankTabClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_ToggleBtnPool.Setup(m_rankToggleItem.gameObject, m_rankToggleGroup);
		m_rankToggleItem.gameObject.SetActive(value: false);
		CloseBtn.AddClickListener(OnBackBtnClick);
		m_LevelPassInfoCtrl = GameObjectUtility.AddControllerToGameObject<SoulAbyssLevelPassInfoController>(m_levelPassInfo);
		EventOnPlayerStrongCharClick = OnStrongCharClick;
		EventOnSelfStrongCharClick -= OnStrongCharClick;
		EventOnSelfStrongCharClick += OnStrongCharClick;
		EventOnPlayerItemClick -= OnPlayerItemClick;
		EventOnPlayerItemClick += OnPlayerItemClick;
		m_LevelPassInfoCtrl.ActionOnPassHeroIconClick = OnPassHeroIconClick;
		m_newRankTabCtrl = GameObjectUtility.AddControllerToGameObject<AbyssChallengeRankTabItemController>(m_newTabObj);
		m_newRankTabCtrl.Init(OnRankTabClick);
		GameObjectUtility.AddControllerToGameObject<AbyssChallengeRankTabItemController>(m_oldTabObj);
		m_oldRankTabPool.Setup(m_oldTabObj, m_rankTabRoot);
		m_oldTabObj.SetActiveSafely(p2: false);
	}

	public void Close(Action p1)
	{
		m_LevelPassInfoCtrl.Hide();
		StateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	public void ShowRankingList(RankingListInfo p1, RankingListType p2, int p3)
	{
		ShowRankingList(p1, p2);
		UpdateRankTabState(p3);
		if (p1 == null)
		{
			AbyssChallengeRankingListItemController abyssChallengeRankingListItemController = m_selfItemCtrl as AbyssChallengeRankingListItemController;
			if (abyssChallengeRankingListItemController != null)
			{
				abyssChallengeRankingListItemController.SetSelfDefaultScore(SoulAbyssUtility.GetFormatDamageNum(0L));
			}
		}
	}

	public void RefreshModeTab(RankingListType p1, List<RankingListType> p2)
	{
		m_oldRankTabPool.Deactive();
		m_newRankTabCtrl.SetActiveSafely(p2: false);
		if (p2.Count <= 1)
		{
			return;
		}
		m_newRankTabCtrl.SetActiveSafely(p2: true);
		m_newRankTabCtrl.UpdateItem(p2.get_Item(0), p2: false, p1 == p2.get_Item(0));
		for (int i = 1; i < p2.Count; i++)
		{
			bool p3 = false;
			AbyssChallengeRankTabItemController abyssChallengeRankTabItemController = m_oldRankTabPool.Allocate(out p3);
			if (p3)
			{
				abyssChallengeRankTabItemController.Init(OnRankTabClick);
			}
			abyssChallengeRankTabItemController.UpdateItem(p2.get_Item(i), p2: true, p1 == p2.get_Item(i));
		}
	}

	public void ShowCompletedLevelInfo(List<CharSimpleInfo> p1, List<PlayerTeamBattleFormationInfo.ReInforceItem> p2)
	{
		m_LevelPassInfoCtrl.Show(p1, p2);
	}

	public void ShowCompletedLevelInfo(AbysslChallengeNewHardCompletedInfo p1)
	{
		m_LevelPassInfoCtrl.Show(p1.CharSimpleInfos, p1.ReInforceSkills);
	}

	protected void OnToggleChange(int p1)
	{
		if (ActionOnRankLevelChange != null)
		{
			ActionOnRankLevelChange(p1);
		}
	}

	private void UpdateRankTabState(int p1)
	{
		foreach (SoulAbyssRankLevelToggleCtrl toggle in m_toggleList)
		{
			toggle.RefreshToggle(p1);
		}
		m_LevelPassInfoCtrl.Hide();
	}

	public virtual void BuildToggles(List<int> p1)
	{
		m_toggleList.Clear();
		m_ToggleBtnPool.Deactive();
		for (int i = 0; i < p1.Count && i < p1.Count; i++)
		{
			bool p2 = false;
			SoulAbyssRankLevelToggleCtrl soulAbyssRankLevelToggleCtrl = m_ToggleBtnPool.Allocate(out p2);
			if (p2)
			{
				soulAbyssRankLevelToggleCtrl.Init(OnToggleChange);
			}
			IAbysslChallengeLevel abysslChallengeLevel = GameStaticVar.gamePlayer._0024TGD<IAbysslChallengeLevel>(p1.get_Item(i));
			soulAbyssRankLevelToggleCtrl.UpdateToggle(i, p1.get_Item(i), (abysslChallengeLevel != null) ? abysslChallengeLevel._0024znE().Name : "");
			m_toggleList.Add(soulAbyssRankLevelToggleCtrl);
		}
	}

	private void OnBackBtnClick()
	{
		if (ActionOnBackBtnClick != null)
		{
			ActionOnBackBtnClick();
		}
	}

	private void OnStrongCharClick(RankingListPlayerInfo p1)
	{
		if (p1 == m_showingPlayerInfo && m_LevelPassInfoCtrl.IsShow())
		{
			m_LevelPassInfoCtrl.Hide();
		}
		else if (ActionOnQueryLevelPassInfo != null)
		{
			ActionOnQueryLevelPassInfo(p1);
			m_showingPlayerInfo = p1;
		}
	}

	private void OnPassHeroIconClick(int p1)
	{
		if (ActionOnPassHeroIconClick != null && m_showingPlayerInfo != null && m_showingPlayerInfo.UserSummary != null)
		{
			ActionOnPassHeroIconClick(m_showingPlayerInfo.UserSummary.UserId, p1);
		}
	}

	private void OnPlayerItemClick(int p1)
	{
		if (ActionOnPlayerItemClick != null)
		{
			ActionOnPlayerItemClick(p1);
		}
	}

	private void OnRankTabClick(RankingListType p1)
	{
		if (ActionOnRankTabClick != null)
		{
			ActionOnRankTabClick(p1);
		}
	}
}
