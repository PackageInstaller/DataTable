using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiuRuProRankUIController : RankingListUIController
{
	private JiuRuProLevelPassInfoController m_levelPassInfoCtrl;

	[AutoBind("./RankButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardButton;

	[AutoBind("./FormationPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_formationRoot;

	public new event Action<UserSummary, GameObject> EventOnPlayerStrongCharClick;

	public event Action<UserSummary, GameObject> EventOnFormationButtonClick;

	public event Action<UserSummary, CharSimpleInfo> EventOnPassHeroIconClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_levelPassInfoCtrl = GameObjectUtility.AddControllerToGameObject<JiuRuProLevelPassInfoController>(m_formationRoot);
		JiuRuProLevelPassInfoController levelPassInfoCtrl = m_levelPassInfoCtrl;
		levelPassInfoCtrl.ActionOnPassHeroIconClick = (Action<UserSummary, CharSimpleInfo>)Delegate.Combine(levelPassInfoCtrl.ActionOnPassHeroIconClick, new Action<UserSummary, CharSimpleInfo>(OnPassHeroIconClick));
	}

	protected override void InitOnBindFieldsCompleted()
	{
		GameObjectUtility.AddControllerToGameObject<JiuRuProRankListItemController>(ScrollPool.poolInfo[0].prefab);
		ScrollPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		ScrollPool.CreatePools();
		m_selfItemCtrl = GameObjectUtility.AddControllerToGameObject<JiuRuProRankListItemController>(SelfItem);
		m_selfItemCtrl.EventOnPlayerStrongCharClick = OnSelfDetailBtnClick;
	}

	protected override void OnPoolObjectCreated(string p1, GameObject p2)
	{
		JiuRuProRankListItemController component = p2.GetComponent<JiuRuProRankListItemController>();
		component.Init(component);
		component.EventOnUIItemNeedFill = OnUIItemNeedFill;
		component.EventOnUIItemClick = OnUIItemClick;
		component.EventOnPlayerStrongCharClick = OnPlayerStrongCharClick;
		component.EventOnFormationButtonClick += OnFormationButtonClick;
	}

	protected override void OnUIItemNeedFill(UIControllerBase p1)
	{
		base.OnUIItemNeedFill(p1);
	}

	public void UpdateRankingList(RankingListType p1, RankingListInfo p2)
	{
		m_formationRoot.SetActiveSafely(p2: false);
		ShowRankingList(p2, p1);
	}

	public void ShowLevelPass(UserSummary p1, List<CharSimpleInfo> p2, GameObject p3)
	{
		m_levelPassInfoCtrl.Show(p1, p2, p3);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(StateCtrl, p1 ? "Open" : "Close", p3: false, p4: true));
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
