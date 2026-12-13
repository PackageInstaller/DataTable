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

	protected override void OnPoolObjectCreated(string _1, GameObject _1)
	{
		JiuRuProRankListItemController component = _1.GetComponent<JiuRuProRankListItemController>();
		component.Init(component);
		component.EventOnUIItemNeedFill = OnUIItemNeedFill;
		component.EventOnUIItemClick = OnUIItemClick;
		component.EventOnPlayerStrongCharClick = OnPlayerStrongCharClick;
		component.EventOnFormationButtonClick += OnFormationButtonClick;
	}

	protected override void OnUIItemNeedFill(UIControllerBase _1)
	{
		base.OnUIItemNeedFill(_1);
	}

	public void UpdateRankingList(RankingListType _1, RankingListInfo _1)
	{
		m_formationRoot.SetActiveSafely(_1: false);
		ShowRankingList(_1, _1);
	}

	public void ShowLevelPass(UserSummary _1, List<CharSimpleInfo> _1, GameObject _1)
	{
		m_levelPassInfoCtrl.Show(_1, _1, _1);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(StateCtrl, _1 ? "Open" : "Close", false, true));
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
