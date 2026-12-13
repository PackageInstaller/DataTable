using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryScoreRewardUIController : UIControllerBase
{
	public Action ActionOnCloseButtonClick;

	public Action<int> ActionOnClaimButtonClick;

	private int m_totalScore;

	private bool m_isPassedHardDifficulty;

	private int m_claimedTopScoreRewardId;

	private List<int> m_scoreRewardIdList;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainState;

	[AutoBind("./Detail/PointsGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_totalScoreText;

	[AutoBind("./Detail/Panels/KnockOut/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private LoopVerticalScrollRect m_verticalScrollRect;

	[AutoBind("./Detail/Panels/KnockOut/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private EasyObjectPool m_objectPool;

	[AutoBind("./Detail/Prefab/Item", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_scoreRewardItemProto;

	[AutoBind("./Detail/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeButton;

	[AutoBind("./BG", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bG;

	[AutoBind("./Detail/Panels/KnockOut/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeButton.AddClickListener(OnCloseButtonClick);
		m_bG.AddClickListener(OnCloseButtonClick);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_scoreRewardItemProto);
		GameObjectUtility.AddControllerToGameObject<CloudGalleryScoreRewardItemUICtrl>(m_scoreRewardItemProto);
		m_objectPool.GetPoolInfoByName("ScoreRewardItem").prefab = m_scoreRewardItemProto;
		m_objectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_objectPool.CreatePools();
	}

	public void ShowUI()
	{
		m_mainState.SetToUIStateExtra("Show");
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

	public void UpdatePanel(int _1, bool _1, int _1, List<int> _1)
	{
		m_totalScore = _1;
		m_isPassedHardDifficulty = _1;
		m_claimedTopScoreRewardId = _1;
		UpdateScoreRewardItemList(_1);
		m_totalScoreText.SetTextSafely(_1.ToString());
		ConfigDataCloudGalleryEntryInfo entryInfo = CloudGalleryHelper.GetEntryInfo();
		m_descText.text = entryInfo.BonusDesc2;
	}

	private void UpdateScoreRewardItemList(List<int> _1)
	{
		m_scoreRewardIdList = _1;
		m_verticalScrollRect.totalCount = _1.Count;
		m_verticalScrollRect.RefillCells();
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		CloudGalleryScoreRewardItemUICtrl component = _1.GetComponent<CloudGalleryScoreRewardItemUICtrl>();
		component.Init();
		component.RegisterItemNeedFillEvent(OnScoreRewardItemFill);
		component.RegisterItemGetRewardEvent(OnGetRewardButtonClick);
	}

	private void OnScoreRewardItemFill(UIControllerBase _1)
	{
		CloudGalleryScoreRewardItemUICtrl cloudGalleryScoreRewardItemUICtrl = _1 as CloudGalleryScoreRewardItemUICtrl;
		if (!(cloudGalleryScoreRewardItemUICtrl != null))
		{
			return;
		}
		int itemIndex = cloudGalleryScoreRewardItemUICtrl.ScrollItemUICtrl.ItemIndex;
		if (itemIndex < 0 || itemIndex >= m_scoreRewardIdList.Count)
		{
			Debug.LogError("CloudGalleryScoreRewardUIController::OnScoreRewardItemFill Index out of range, ItemIndex:{0}", itemIndex);
		}
		ConfigDataCloudGalleryScoreRewardInfo configDataCloudGalleryScoreRewardInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(m_scoreRewardIdList.get_Item(itemIndex));
		string text = "UnReached";
		if (m_scoreRewardIdList.IndexOf(m_claimedTopScoreRewardId) >= itemIndex)
		{
			text = ((UnityEngine.Random.Range(0, 2) == 0) ? "Receive01" : "Receive02");
		}
		else if (m_totalScore >= configDataCloudGalleryScoreRewardInfo.Score)
		{
			text = "Receive03";
			foreach (CloudGalleryCondInfo unlockCondition in configDataCloudGalleryScoreRewardInfo.UnlockConditions)
			{
				if (unlockCondition.CondType == CloudGalleryConditionType.CloudGalleryConditionType_CompleteDifficultyRound && !m_isPassedHardDifficulty)
				{
					text = "UnReceive";
				}
			}
		}
		string text2 = ((itemIndex % 2 == 0) ? "White" : "Normal");
		cloudGalleryScoreRewardItemUICtrl.UpdateView(text, text2, configDataCloudGalleryScoreRewardInfo);
	}

	private void OnGetRewardButtonClick(int _1)
	{
		if (ActionOnClaimButtonClick != null)
		{
			ActionOnClaimButtonClick(_1);
		}
	}

	private void OnCloseButtonClick()
	{
		if (ActionOnCloseButtonClick != null)
		{
			ActionOnCloseButtonClick();
		}
	}
}
