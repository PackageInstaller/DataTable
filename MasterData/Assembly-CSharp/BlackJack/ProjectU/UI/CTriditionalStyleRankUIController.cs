using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleRankUIController : AbyssChallengeRankingListUIController
{
	public Action<int> ActionOnPlayerItemClick;

	public Action<RankingListPlayerInfo> ActionOnQueryLevelPassInfo;

	private SoulAbyssLevelPassInfoController m_LevelPassInfoCtrl;

	private RankingListPlayerInfo m_showingPlayerInfo;

	private const RankingListType CurRankingListType = RankingListType.RankingListType_CTriditionalStyleInfinityDamage;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./AbyssTip", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_levelPassInfo;

	public Action ActionOnCloseBtnClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.AddClickListener(OnCloseBtnClick);
		m_LevelPassInfoCtrl = GameObjectUtility.AddControllerToGameObject<SoulAbyssLevelPassInfoController>(m_levelPassInfo);
		EventOnPlayerStrongCharClick = OnStrongCharClick;
		EventOnSelfStrongCharClick -= OnStrongCharClick;
		EventOnSelfStrongCharClick += OnStrongCharClick;
		EventOnPlayerItemClick -= OnPlayerItemClick;
		EventOnPlayerItemClick += OnPlayerItemClick;
		m_LevelPassInfoCtrl.ActionOnPassHeroIconClick = OnPassHeroIconClick;
	}

	protected override void InitOnBindFieldsCompleted()
	{
		GameObjectUtility.AddControllerToGameObject<CTriditionalStyleRankListItemController>(ScrollPool.poolInfo[0].prefab);
		ScrollPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		ScrollPool.CreatePools();
		m_selfItemCtrl = GameObjectUtility.AddControllerToGameObject<CTriditionalStyleRankListItemController>(SelfItem);
		m_selfItemCtrl.EventOnPlayerStrongCharClick = OnSelfStrongCharBtnClick;
	}

	public void ShowUI(int _1)
	{
		string text = RankingListHelper._0024Ykb(RankingListType.RankingListType_CTriditionalStyleInfinityDamage, _1);
		m_rankingListInfo = GameStaticVar.gamePlayer._0024Lzd(text);
		ShowRankingList(m_rankingListInfo);
		m_mainState.SetToUIStateExtra("Open");
	}

	public void CloseUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	private void ShowRankingList(RankingListInfo _1)
	{
		ShowRankingList(_1, RankingListType.RankingListType_CTriditionalStyleInfinityDamage);
		if (_1 == null)
		{
			AbyssChallengeRankingListItemController abyssChallengeRankingListItemController = m_selfItemCtrl as AbyssChallengeRankingListItemController;
			if (abyssChallengeRankingListItemController != null)
			{
				abyssChallengeRankingListItemController.SetSelfDefaultScore(SoulAbyssUtility.GetFormatDamageNum(0L));
			}
		}
	}

	public void ShowCompletedLevelInfo(List<CharSimpleInfo> _1)
	{
		m_LevelPassInfoCtrl.Show(_1, null);
	}

	public void HideCompletedLevelInfo()
	{
		m_LevelPassInfoCtrl.Hide();
	}

	private void OnCloseBtnClick()
	{
		ActionOnCloseBtnClick?.Invoke();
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
		if (m_showingPlayerInfo?.UserSummary != null)
		{
			CharacterSinlgeDetailUITask.ShowCharacterSingleDetailInfo(m_showingPlayerInfo.UserSummary.UserId, _1);
		}
	}

	private void OnPlayerItemClick(int _1)
	{
		if (ActionOnPlayerItemClick != null)
		{
			ActionOnPlayerItemClick(_1);
		}
	}
}
