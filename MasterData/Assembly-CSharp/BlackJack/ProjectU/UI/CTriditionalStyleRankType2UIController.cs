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
		ScrollPool.poolInfo[0].prefab.SetActiveSafely(p2: false);
	}

	protected override void OnPoolObjectCreated(string p1, GameObject p2)
	{
		CTriditionalStyleRankingListItemController component = p2.GetComponent<CTriditionalStyleRankingListItemController>();
		component.Init(component);
		component.EventOnUIItemNeedFill = OnUIItemNeedFill;
		component.EventOnUIItemClick = OnUIItemClick;
		component.EventOnPlayerStrongCharClick = OnPlayerStrongCharClick;
		component.EventOnFormationButtonClick += OnFormationButtonClick;
	}

	public void ShowRankingList(RankingListInfo p1, RankingListType p2, int p3)
	{
		ShowRankingList(p1, p2);
		UpdateRankTabState(p3);
		if (p1 == null)
		{
			CTriditionalStyleRankingListItemController cTriditionalStyleRankingListItemController = m_selfItemCtrl as CTriditionalStyleRankingListItemController;
			if (cTriditionalStyleRankingListItemController != null)
			{
				cTriditionalStyleRankingListItemController.SetSelfDefaultScore(SoulAbyssUtility.GetFormatDamageNum(0L));
			}
		}
	}

	public virtual void BuildToggles(int p1, List<int> p2)
	{
		m_toggleList.Clear();
		m_ToggleBtnPool.Deactive();
		for (int i = 0; i < p2.Count && i < p2.Count; i++)
		{
			bool p3 = false;
			CTriditionalStyleRankLevelToggleCtrl cTriditionalStyleRankLevelToggleCtrl = m_ToggleBtnPool.Allocate(out p3);
			if (p3)
			{
				cTriditionalStyleRankLevelToggleCtrl.Init(OnToggleChange);
			}
			string extRankTab = CTriditionalStyleUtil.GetExtRankTab(p1, p2.get_Item(i));
			cTriditionalStyleRankLevelToggleCtrl.UpdateToggle(i, p2.get_Item(i), extRankTab);
			m_toggleList.Add(cTriditionalStyleRankLevelToggleCtrl);
		}
	}

	public void ShowLevelPass(UserSummary p1, List<CharSimpleInfo> p2, GameObject p3)
	{
		m_levelPassInfoCtrl.Show(p1, p2, p3);
	}

	public void Close(Action p1)
	{
		m_levelPassInfoCtrl.Hide();
		StateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void UpdateRankTabState(int p1)
	{
		foreach (CTriditionalStyleRankLevelToggleCtrl toggle in m_toggleList)
		{
			toggle.RefreshToggle(p1);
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

	protected void OnToggleChange(int p1)
	{
		if (EventOnRankLevelChange != null)
		{
			EventOnRankLevelChange(p1);
		}
	}

	private void OnPlayerStrongCharClick(UIControllerBase p1)
	{
		RankingListItemController rankingListItemController = p1 as RankingListItemController;
		RankingListPlayerInfo rankingListPlayerInfo = ((m_rankingListInfo != null && m_rankingListInfo.PlayerList.Count > rankingListItemController.ItemIndex) ? m_rankingListInfo.PlayerList.get_Item(rankingListItemController.ItemIndex) : null);
		if (rankingListPlayerInfo != null && EventOnPlayerStrongCharClick != null)
		{
			EventOnPlayerStrongCharClick(rankingListPlayerInfo.UserSummary, rankingListItemController.CharImage.gameObject);
		}
	}

	private void OnSelfDetailBtnClick(UIControllerBase p1)
	{
		if (EventOnPlayerStrongCharClick != null)
		{
			EventOnPlayerStrongCharClick(GameStaticVar.gamePlayer._0024izD(), m_selfItemCtrl.CharImage.gameObject);
		}
	}

	private void OnFormationButtonClick(UserSummary p1, GameObject p2)
	{
		if (EventOnFormationButtonClick != null)
		{
			EventOnFormationButtonClick(p1, p2);
		}
	}

	private void OnPassHeroIconClick(UserSummary p1, CharSimpleInfo p2)
	{
		if (EventOnPassHeroIconClick != null)
		{
			EventOnPassHeroIconClick(p1, p2);
		}
	}
}
