using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryScoreRewardItemUICtrl : UIControllerBase
{
	private ConfigDataCloudGalleryScoreRewardInfo m_configDataScoreRewardInfo;

	private Action<int> ActionOnClaimButtonClick;

	public const string ClaimButton_Received1 = "Receive01";

	public const string ClaimButton_Received2 = "Receive02";

	public const string ClaimButton_CanReceive = "Receive03";

	public const string ClaimButton_CantReceive = "UnReceive";

	public const string ClaimButton_NoButton = "UnReached";

	public const string BackgroudState_White = "White";

	public const string BackgroudState_Normal = "Normal";

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_backgroundUIStateCtrl;

	[AutoBind("./NumState/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_rewardItemRoot;

	[AutoBind("./ReceiveGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_claimButtonUIStateCtrl;

	[AutoBind("./ReceiveGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_claimButton;

	public ScrollItemBaseUIController ScrollItemUICtrl { get; set; }

	public void Init()
	{
		ScrollItemUICtrl = GetComponent<ScrollItemBaseUIController>();
		ScrollItemUICtrl.Init(this);
		m_claimButton.AddClickListener(OnClaimButtonClick);
	}

	public void UpdateView(string p1, string p2, ConfigDataCloudGalleryScoreRewardInfo p3)
	{
		m_configDataScoreRewardInfo = p3;
		CommonLogicUtil.ConvertDropIdToBagItemBase(p3.RewardGroupId, out var p4);
		FillRewardItems(m_rewardItemRoot, p4);
		m_claimButtonUIStateCtrl.SetToUIStateExtra(p1);
		m_backgroundUIStateCtrl.SetToUIStateExtra(p2);
		m_scoreText.text = p3.Score.ToString();
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemUICtrl.EventOnUIItemNeedFill = p1;
	}

	public void RegisterItemGetRewardEvent(Action<int> p1)
	{
		ActionOnClaimButtonClick = p1;
	}

	public void OnClaimButtonClick()
	{
		if (ActionOnClaimButtonClick != null)
		{
			ActionOnClaimButtonClick(m_configDataScoreRewardInfo.ID);
		}
	}

	private void FillRewardItems(RectTransform p1, List<BagItem> p2)
	{
		int num = p2?.Count ?? 0;
		GameObjectUtility.SetGameObjectChildrenActiveCount(p1.gameObject, num);
		CommonItemIconUIController commonItemIconUIController = null;
		for (int i = 0; i < 1; i++)
		{
			commonItemIconUIController = ((p1.childCount > i) ? p1.GetChild(i).GetComponent<CommonItemIconUIController>() : UIUtility.AttachCommonItemIconCtrl(p1, p2: true, p3: false));
			if (null != commonItemIconUIController)
			{
				if (i >= num)
				{
					commonItemIconUIController.SetNoItemInfo();
					continue;
				}
				commonItemIconUIController.RegisterDefaultItemClick();
				commonItemIconUIController.SetItemInfo(p2.get_Item(i));
				commonItemIconUIController.SetSmall();
			}
		}
	}
}
