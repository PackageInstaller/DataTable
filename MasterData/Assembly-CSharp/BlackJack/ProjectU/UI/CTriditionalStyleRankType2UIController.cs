using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleRankType2UIController : RankingListUIController
{
	private RankingListPlayerInfo m_showingPlayerInfo;

	private JiuRuProLevelPassInfoController m_levelPassInfoCtrl;

	protected GameObjectPool<CTriditionalStyleRankLevelToggleCtrl> m_ToggleBtnPool = new GameObjectPool<CTriditionalStyleRankLevelToggleCtrl>();

	protected List<CTriditionalStyleRankLevelToggleCtrl> m_toggleList = new List<CTriditionalStyleRankLevelToggleCtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Margin/ToggleScrollRect/ViewPort/ToggleGroup/BattleToggle/Group/ToggleItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankToggleGroup;

	[AutoBind("./Margin/ToggleScrollRect/ViewPort/ToggleGroup/BattleToggle/Group/ToggleItem/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankToggleItem;

	[AutoBind("./FormationPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelPassInfo;

	[AutoBind("./AchievementButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardButton;

	public event Action EventOnBackBtnClick;

	public event Action<int> EventOnRankLevelChange;

	public new event Action<UserSummary, GameObject> EventOnPlayerStrongCharClick;

	public event Action<UserSummary, GameObject> EventOnFormationButtonClick;

	public event Action<UserSummary, CharSimpleInfo> EventOnPassHeroIconClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_ToggleBtnPool.Setup(m_rankToggleItem.gameObject, m_rankToggleGroup);
		m_rankToggleItem.gameObject.SetActive(value: false);
		CloseBtn.AddClickListener(OnBackBtnClick);
		m_levelPassInfoCtrl = GameObjectUtility.AddControllerToGameObject<JiuRuProLevelPassInfoController>(m_levelPassInfo);
		m_levelPassInfoCtrl.ActionOnPassHeroIconClick = OnPassHeroIconClick;
	}

	protected override void InitOnBindFieldsCompleted()
	{
		GameObjectUtility.AddControllerToGameObject<CTriditionalStyleRankingListItemController>(ScrollPool.poolInfo[0].prefab);
		ScrollPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		ScrollPool.CreatePools();
		CTriditionalStyleRankingListItemController cTriditionalStyleRankingListItemController = GameObjectUtility.AddControllerToGameObject<CTriditionalStyleRankingListItemController>(SelfItem);
		cTriditionalStyleRankingListItemController.Init(cTriditionalStyleRankingListItemController);
		cTriditionalStyleRankingListItemController.EventOnPlayerStrongCharClick = OnSelfDetailBtnClick;
		cTriditionalStyleRankingListItemController.EventOnFormationButtonClick += OnFormationButtonClick;
		m_selfItemCtrl = cTriditionalStyleRankingListItemController;
		ScrollPool.poolInfo[0].prefab.SetActiveSafely(_1: false);
	}

	protected override void OnPoolObjectCreated(string _1, GameObject _1)
	{
		CTriditionalStyleRankingListItemController component = _1.GetComponent<CTriditionalStyleRankingListItemController>();
		component.Init(component);
		component.EventOnUIItemNeedFill = OnUIItemNeedFill;
		component.EventOnUIItemClick = OnUIItemClick;
		component.EventOnPlayerStrongCharClick = OnPlayerStrongCharClick;
		component.EventOnFormationButtonClick += OnFormationButtonClick;
	}

	public void ShowRankingList(RankingListInfo _1, RankingListType _1, int _1)
	{
		ShowRankingList(_1, _1);
		UpdateRankTabState(_1);
		if (_1 == null)
		{
			CTriditionalStyleRankingListItemController cTriditionalStyleRankingListItemController = m_selfItemCtrl as CTriditionalStyleRankingListItemController;
			if (cTriditionalStyleRankingListItemController != null)
			{
				cTriditionalStyleRankingListItemController.SetSelfDefaultScore(SoulAbyssUtility.GetFormatDamageNum(0L));
			}
		}
	}

	public virtual void BuildToggles(int _1, List<int> _1)
	{
		m_toggleList.Clear();
		m_ToggleBtnPool.Deactive();
		for (int i = 0; i < _1.Count && i < _1.Count; i++)
		{
			bool _2 = false;
			CTriditionalStyleRankLevelToggleCtrl cTriditionalStyleRankLevelToggleCtrl = m_ToggleBtnPool.Allocate(out _2);
			if (_2)
			{
				cTriditionalStyleRankLevelToggleCtrl.Init(OnToggleChange);
			}
			string extRankTab = CTriditionalStyleUtil.GetExtRankTab(_1, _1.get_Item(i));
			cTriditionalStyleRankLevelToggleCtrl.UpdateToggle(i, _1.get_Item(i), extRankTab);
			m_toggleList.Add(cTriditionalStyleRankLevelToggleCtrl);
		}
	}

	public void ShowLevelPass(UserSummary _1, List<CharSimpleInfo> _1, GameObject _1)
	{
		m_levelPassInfoCtrl.Show(_1, _1, _1);
	}

	public void Close(Action _1)
	{
		m_levelPassInfoCtrl.Hide();
		StateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void UpdateRankTabState(int _1)
	{
		foreach (CTriditionalStyleRankLevelToggleCtrl toggle in m_toggleList)
		{
			toggle.RefreshToggle(_1);
		}
		m_levelPassInfoCtrl.Hide();
	}

	private void OnBackBtnClick()
	{
		if (EventOnBackBtnClick != null)
		{
			EventOnBackBtnClick();
		}
	}

	protected void OnToggleChange(int _1)
	{
		if (EventOnRankLevelChange != null)
		{
			EventOnRankLevelChange(_1);
		}
	}

	private void OnPlayerStrongCharClick(UIControllerBase _1)
	{
		RankingListItemController rankingListItemController = _1 as RankingListItemController;
		RankingListPlayerInfo rankingListPlayerInfo = ((m_rankingListInfo != null && m_rankingListInfo.PlayerList.Count > rankingListItemController.ItemIndex) ? m_rankingListInfo.PlayerList.get_Item(rankingListItemController.ItemIndex) : null);
		if (rankingListPlayerInfo != null && EventOnPlayerStrongCharClick != null)
		{
			EventOnPlayerStrongCharClick(rankingListPlayerInfo.UserSummary, rankingListItemController.CharImage.gameObject);
		}
	}

	private void OnSelfDetailBtnClick(UIControllerBase _1)
	{
		if (EventOnPlayerStrongCharClick != null)
		{
			EventOnPlayerStrongCharClick(GameStaticVar.gamePlayer._0024OSD(), m_selfItemCtrl.CharImage.gameObject);
		}
	}

	private void OnFormationButtonClick(UserSummary _1, GameObject _1)
	{
		if (EventOnFormationButtonClick != null)
		{
			EventOnFormationButtonClick(_1, _1);
		}
	}

	private void OnPassHeroIconClick(UserSummary _1, CharSimpleInfo _1)
	{
		if (EventOnPassHeroIconClick != null)
		{
			EventOnPassHeroIconClick(_1, _1);
		}
	}
}
