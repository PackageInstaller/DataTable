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

	public void UpdateView(string _1, string _1, ConfigDataCloudGalleryScoreRewardInfo _1)
	{
		m_configDataScoreRewardInfo = _1;
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1.RewardGroupId, out var _2);
		FillRewardItems(m_rewardItemRoot, _2);
		m_claimButtonUIStateCtrl.SetToUIStateExtra(_1);
		m_backgroundUIStateCtrl.SetToUIStateExtra(_1);
		m_scoreText.text = _1.Score.ToString();
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemUICtrl.EventOnUIItemNeedFill = _1;
	}

	public void RegisterItemGetRewardEvent(Action<int> _1)
	{
		ActionOnClaimButtonClick = _1;
	}

	public void OnClaimButtonClick()
	{
		if (ActionOnClaimButtonClick != null)
		{
			ActionOnClaimButtonClick(m_configDataScoreRewardInfo.ID);
		}
	}

	private void FillRewardItems(RectTransform _1, List<BagItem> _1)
	{
		int num = _1?.Count ?? 0;
		GameObjectUtility.SetGameObjectChildrenActiveCount(_1.gameObject, num);
		CommonItemIconUIController commonItemIconUIController = null;
		for (int i = 0; i < 1; i++)
		{
			commonItemIconUIController = ((_1.childCount > i) ? _1.GetChild(i).GetComponent<CommonItemIconUIController>() : UIUtility.AttachCommonItemIconCtrl(_1, true, false));
			if (null != commonItemIconUIController)
			{
				if (i >= num)
				{
					commonItemIconUIController.SetNoItemInfo();
					continue;
				}
				commonItemIconUIController.RegisterDefaultItemClick();
				commonItemIconUIController.SetItemInfo(_1.get_Item(i));
				commonItemIconUIController.SetSmall();
			}
		}
	}
}
