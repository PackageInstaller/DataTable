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
		m_rewardPrefabObj.SetActiveSafely(p2: false);
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public bool IsInShowState()
	{
		return m_rootStateCtrl.CheckCurrentUIState("Show");
	}

	public void UpdateSelfInfo(int p1)
	{
		m_selfScore = p1;
		UIUtility.SetSelfPlayerHeadIcon(playerCtx.GamePlayer._0024yjD(), m_charImage, m_rarityImage, m_headFrameDummy);
		m_levelText.text = playerCtx.GamePlayer._0024wjD().ToString();
		m_scoreValueText.text = p1.ToString();
	}

	public void UpdateListView(List<MoziRoadRewardItemData> p1, bool p2 = true)
	{
		m_rewardList = p1;
		m_scrollView.totalCount = p1?.Count ?? 0;
		m_scrollView.RefillCells((!p2) ? m_scrollView.StartItemIndex : 0, p2);
	}

	private void OnRewardItemCreate(string p1, GameObject p2)
	{
		MoziRoadRewardItemUIController moziRoadRewardItemUIController = GameObjectUtility.AddControllerToGameObject<MoziRoadRewardItemUIController>(p2);
		moziRoadRewardItemUIController.EventOnUIItemUpdate = OnRewardItemUpdate;
		moziRoadRewardItemUIController.EventOnGetBtnClick = OnRewardGetBtnClick;
	}

	private void OnRewardItemUpdate(MoziRoadRewardItemUIController p1)
	{
		if ((bool)p1)
		{
			p1.UpdateView(m_rewardList.GetValueSafely(p1.ItemIndex), m_selfScore);
		}
	}

	private void OnRewardGetBtnClick(MoziRoadRewardItemUIController p1)
	{
		if (p1 != null && EventOnRewardGetBtnClick != null)
		{
			EventOnRewardGetBtnClick(p1.Data);
		}
	}
}
