using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XiYouGuardChallengeUIController : UIControllerBase
{
	public Action ActionOnCloseBtnClick;

	public Action ActionOnRankBtnClick;

	public Action<int, int> ActionOnChallengeStartBattle;

	public Action<int> ActionOnOverrideRecordItemReview;

	private List<XiyouBossBattleInfo> m_bossInfos;

	private XiYouChallengeRecorderUIController m_recorderCtrl;

	private XiYouChallengeRewardUIController m_rewardReviewCtrl;

	private GameObjectPool<XiYouGuardChallengeItemUIController> m_challengeItemPool = new GameObjectPool<XiYouGuardChallengeItemUIController>();

	private const string RecordPanelPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouChooseRecordPanel.prefab";

	private const string RewardPanelPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouHarmRewardPrefab.prefab";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./LeftRoot/Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recordRoot;

	[AutoBind("./LevelScroll/ViewPort/LevelItemContents", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_challengeItemRoot;

	[AutoBind("./LevelScroll/ViewPort/LevelItemContents/StageItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_challengeItemProto;

	[AutoBind("./LeftRoot/ButtonGroup/RuleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankBtn;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_challengeItemPool.Setup(m_challengeItemProto, m_challengeItemRoot);
		m_challengeItemProto.SetActive(value: false);
		m_recorderCtrl = UIUtility.AttachPrefabCtrl<XiYouChallengeRecorderUIController>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouChooseRecordPanel.prefab", m_recordRoot.transform, _1: false);
		m_closeBtn.AddClickListener(OnCloseBtnClick);
		m_rankBtn.AddClickListener(OnRankBtnClick);
		m_explainBtn.AddClickListener(OnExplainBtnClick);
	}

	public void ShowUI(List<XiyouBossBattleInfo> _1, List<XiyouGameRecordInfo> _1, bool _1 = true)
	{
		m_bossInfos = _1;
		m_challengeItemPool.Deactive();
		foreach (XiyouBossBattleInfo item in _1)
		{
			XiYouGuardChallengeItemUIController xiYouGuardChallengeItemUIController = m_challengeItemPool.Allocate();
			xiYouGuardChallengeItemUIController.FillInfo(item);
			xiYouGuardChallengeItemUIController.ActionOnRewardReview = OnRewardReviewBtnClick;
			xiYouGuardChallengeItemUIController.ActionOnStartBattle = OnStartBattleBtnClick;
		}
		m_recorderCtrl.ShowInfos(_1);
		if (_1)
		{
			m_mainState.SetToUIStateExtra("Show");
		}
	}

	public void CloseUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void OnCloseBtnClick()
	{
		if (ActionOnCloseBtnClick != null)
		{
			ActionOnCloseBtnClick();
		}
	}

	private void OnRankBtnClick()
	{
		if (ActionOnRankBtnClick != null)
		{
			ActionOnRankBtnClick();
		}
	}

	private void OnExplainBtnClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_XiYouBossChallenge);
	}

	private void OnRewardReviewBtnClick(int _1)
	{
		if (m_rewardReviewCtrl == null)
		{
			m_rewardReviewCtrl = UIUtility.AttachPrefabCtrl<XiYouChallengeRewardUIController>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouHarmRewardPrefab.prefab", transform, _1: false);
			m_rewardReviewCtrl.ActionOnClose = () =>
			{
				m_rewardReviewCtrl.CloseUI();
			};
		}
		XiyouBossBattleInfo xiyouBossBattleInfo = m_bossInfos.Find((XiyouBossBattleInfo xiyouBossBattleInfo2) => xiyouBossBattleInfo2.Id == _1);
		m_rewardReviewCtrl.ShowRewardPreview(xiyouBossBattleInfo);
	}

	private void OnStartBattleBtnClick(int _1)
	{
		if (ActionOnChallengeStartBattle != null && m_recorderCtrl != null)
		{
			ActionOnChallengeStartBattle(m_recorderCtrl.SelectedRecordId, _1);
		}
	}
}
