using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MoziRoadRewardUIController : UIControllerBase
{
	public Action<MoziRoadRewardItemData> EventOnRewardGetBtnClick;

	private int m_selfScore;

	private List<MoziRoadRewardItemData> m_rewardList;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/PlayerInfo/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./Detail/PlayerInfo/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./Detail/PlayerInfo/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_headFrameDummy;

	[AutoBind("./Detail/PlayerInfo/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Detail/PlayerInfo/ScoreValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreValueText;

	[AutoBind("./Detail/RewardPanel/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollView;

	[AutoBind("./Detail/RewardPanel/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_rewardPool;

	[AutoBind("./Detail/RewardPanel/Prefabs/RewardItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardPrefabObj;

	private ProjectUPlayerContext playerCtx => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardPool.EventOnPoolObjectCreated += OnRewardItemCreate;
		m_rewardPool.CreatePools();
		m_rewardPrefabObj.SetActiveSafely(_1: false);
	}

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public bool IsInShowState()
	{
		return m_rootStateCtrl.CheckCurrentUIState("Show");
	}

	public void UpdateSelfInfo(int _1)
	{
		m_selfScore = _1;
		UIUtility.SetSelfPlayerHeadIcon(playerCtx.GamePlayer._0024wiD(), m_charImage, m_rarityImage, m_headFrameDummy);
		m_levelText.text = playerCtx.GamePlayer._0024uiD().ToString();
		m_scoreValueText.text = _1.ToString();
	}

	public void UpdateListView(List<MoziRoadRewardItemData> _1, bool _1 = true)
	{
		m_rewardList = _1;
		m_scrollView.totalCount = _1?.Count ?? 0;
		m_scrollView.RefillCells((!_1) ? m_scrollView.StartItemIndex : 0, _1);
	}

	private void OnRewardItemCreate(string _1, GameObject _1)
	{
		MoziRoadRewardItemUIController moziRoadRewardItemUIController = GameObjectUtility.AddControllerToGameObject<MoziRoadRewardItemUIController>(_1);
		moziRoadRewardItemUIController.EventOnUIItemUpdate = OnRewardItemUpdate;
		moziRoadRewardItemUIController.EventOnGetBtnClick = OnRewardGetBtnClick;
	}

	private void OnRewardItemUpdate(MoziRoadRewardItemUIController _1)
	{
		if ((bool)_1)
		{
			_1.UpdateView(m_rewardList.GetValueSafely(_1.ItemIndex), m_selfScore);
		}
	}

	private void OnRewardGetBtnClick(MoziRoadRewardItemUIController _1)
	{
		if (_1 != null && EventOnRewardGetBtnClick != null)
		{
			EventOnRewardGetBtnClick(_1.Data);
		}
	}
}
