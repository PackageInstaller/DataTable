using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BackFlow;

public class RecActivityPreviewUIController : UIControllerBase
{
	public Action<int, ConfigDataBackFlowActivity> ActionOnGetPreviewRewardClick;

	public Action<int> ActionOnGoToBtnClick;

	private RecActivityItemUIController m_recBannerCtrl;

	private int m_recInfoId;

	private GameObjectPool<CommonItemIconUIController> m_iconItemPool = new GameObjectPool<CommonItemIconUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./ActivityRecommendItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recActivityBannerItem;

	[AutoBind("./RewardGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemsRoot;

	[AutoBind("./RightGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playTitle;

	[AutoBind("./RightGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playDesc;

	[AutoBind("./RightGroup/WatchButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_gotoBtn;

	[AutoBind("./BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	public int RecPreviewInfoId => m_recInfoId;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_iconItemPool.Setup(asset, m_rewardItemsRoot);
		m_recBannerCtrl = GameObjectUtility.AddControllerToGameObject<RecActivityItemUIController>(m_recActivityBannerItem);
		m_backBtn.AddClickListener(() =>
		{
			HidePreview();
		});
		m_gotoBtn.AddClickListener(OnGoToBtnClick);
	}

	public void ShowPreview(ConfigDataBackFlowActivity _1, int _1)
	{
		m_recBannerCtrl.SetPreviewClickReward(_1, _1);
		m_recBannerCtrl.ActionOnRecActivityPreviewReward = OnGetRewardClick;
		ConfigDataBackFlowHeadlinesItemInfo configDataBackFlowHeadlinesItemInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowHeadlinesItemInfo(_1);
		if (configDataBackFlowHeadlinesItemInfo == null)
		{
			Debug.LogError("BackFlowHeadlinesItemInfo not found: " + _1);
			return;
		}
		m_recInfoId = _1;
		m_iconItemPool.Deactive();
		foreach (int dropItem in configDataBackFlowHeadlinesItemInfo.DropItems)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(dropItem);
			if (configDataItemInfo == null)
			{
				Debug.LogError("item cfg not found: " + dropItem);
				continue;
			}
			CommonItemIconUIController commonItemIconUIController = m_iconItemPool.Allocate();
			commonItemIconUIController.Init();
			commonItemIconUIController.SetItemInfo(configDataItemInfo.ItemType, configDataItemInfo.ID);
			commonItemIconUIController.RegisterDefaultItemClick();
		}
		m_playTitle.SetTextSafely(ConfigDataUtils._0024MGb(configDataBackFlowHeadlinesItemInfo.PlayTitleKey));
		m_playDesc.SetTextSafely(ConfigDataUtils._0024MGb(configDataBackFlowHeadlinesItemInfo.PlayDescKey));
		m_gotoBtn.SetActiveSafely(configDataBackFlowHeadlinesItemInfo.GameFunctionType != GameFunctionType.GameFunctionType_None);
		m_mainState.SetToUIStateExtra("Show");
	}

	private void OnGetRewardClick(ConfigDataBackFlowActivity _1, int _1)
	{
		if (ActionOnGetPreviewRewardClick != null)
		{
			ActionOnGetPreviewRewardClick(_1, _1);
		}
	}

	private void OnGoToBtnClick()
	{
		if (ActionOnGoToBtnClick != null)
		{
			ActionOnGoToBtnClick(m_recInfoId);
		}
	}

	public void HidePreview(bool _1 = false)
	{
		if (!gameObject.activeSelf)
		{
			_1 = true;
		}
		m_mainState.SetToUIStateExtra("Close", _1);
	}
}
