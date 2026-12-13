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
		m_oldTabObj.SetActiveSafely(_1: false);
	}

	public void Close(Action _1)
	{
		m_LevelPassInfoCtrl.Hide();
		StateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public void ShowRankingList(RankingListInfo _1, RankingListType _1, int _1)
	{
		ShowRankingList(_1, _1);
		UpdateRankTabState(_1);
		if (_1 == null)
		{
			AbyssChallengeRankingListItemController abyssChallengeRankingListItemController = m_selfItemCtrl as AbyssChallengeRankingListItemController;
			if (abyssChallengeRankingListItemController != null)
			{
				abyssChallengeRankingListItemController.SetSelfDefaultScore(SoulAbyssUtility.GetFormatDamageNum(0L));
			}
		}
	}

	public void RefreshModeTab(RankingListType _1, List<RankingListType> _1)
	{
		m_oldRankTabPool.Deactive();
		m_newRankTabCtrl.SetActiveSafely(_1: false);
		if (_1.Count <= 1)
		{
			return;
		}
		m_newRankTabCtrl.SetActiveSafely(_1: true);
		m_newRankTabCtrl.UpdateItem(_1.get_Item(0), _1: false, _1 == _1.get_Item(0));
		for (int i = 1; i < _1.Count; i++)
		{
			bool _2 = false;
			AbyssChallengeRankTabItemController abyssChallengeRankTabItemController = m_oldRankTabPool.Allocate(out _2);
			if (_2)
			{
				abyssChallengeRankTabItemController.Init(OnRankTabClick);
			}
			abyssChallengeRankTabItemController.UpdateItem(_1.get_Item(i), _1: true, _1 == _1.get_Item(i));
		}
	}

	public void ShowCompletedLevelInfo(List<CharSimpleInfo> _1, List<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		m_LevelPassInfoCtrl.Show(_1, _1);
	}

	public void ShowCompletedLevelInfo(AbysslChallengeNewHardCompletedInfo _1)
	{
		m_LevelPassInfoCtrl.Show(_1.CharSimpleInfos, _1.ReInforceSkills);
	}

	protected void OnToggleChange(int _1)
	{
		if (ActionOnRankLevelChange != null)
		{
			ActionOnRankLevelChange(_1);
		}
	}

	private void UpdateRankTabState(int _1)
	{
		foreach (SoulAbyssRankLevelToggleCtrl toggle in m_toggleList)
		{
			toggle.RefreshToggle(_1);
		}
		m_LevelPassInfoCtrl.Hide();
	}

	public virtual void BuildToggles(List<int> _1)
	{
		m_toggleList.Clear();
		m_ToggleBtnPool.Deactive();
		for (int i = 0; i < _1.Count && i < _1.Count; i++)
		{
			bool _2 = false;
			SoulAbyssRankLevelToggleCtrl soulAbyssRankLevelToggleCtrl = m_ToggleBtnPool.Allocate(out _2);
			if (_2)
			{
				soulAbyssRankLevelToggleCtrl.Init(OnToggleChange);
			}
			IAbysslChallengeLevel abysslChallengeLevel = GameStaticVar.gamePlayer._0024tAD<IAbysslChallengeLevel>(_1.get_Item(i));
			soulAbyssRankLevelToggleCtrl.UpdateToggle(i, _1.get_Item(i), (abysslChallengeLevel != null) ? abysslChallengeLevel._0024rEE().Name : "");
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

	private void OnStrongCharClick(RankingListPlayerInfo _1)
	{
		if (_1 == m_showingPlayerInfo && m_LevelPassInfoCtrl.IsShow())
		{
			m_LevelPassInfoCtrl.Hide();
		}
		else if (ActionOnQueryLevelPassInfo != null)
		{
			ActionOnQueryLevelPassInfo(_1);
			m_showingPlayerInfo = _1;
		}
	}

	private void OnPassHeroIconClick(int _1)
	{
		if (ActionOnPassHeroIconClick != null && m_showingPlayerInfo != null && m_showingPlayerInfo.UserSummary != null)
		{
			ActionOnPassHeroIconClick(m_showingPlayerInfo.UserSummary.UserId, _1);
		}
	}

	private void OnPlayerItemClick(int _1)
	{
		if (ActionOnPlayerItemClick != null)
		{
			ActionOnPlayerItemClick(_1);
		}
	}

	private void OnRankTabClick(RankingListType _1)
	{
		if (ActionOnRankTabClick != null)
		{
			ActionOnRankTabClick(_1);
		}
	}
}
