using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BackFlow;

public class RecActivityItemUIController : UIControllerBase
{
	public Action<ConfigDataBackFlowActivity, int> ActionOnRecActivityPreview;

	public Action<ConfigDataBackFlowActivity, int> ActionOnRecActivityPreviewReward;

	private int m_recItemInfoId;

	private ConfigDataBackFlowActivity m_backFlowInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./WatchButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_previewBtn;

	[AutoBind("./WatchButton/RedPoint", AutoBindAttribute.InitState.NotInit, true)]
	public RedPointComponent m_redComp1;

	[AutoBind("./RewardButton/RedPoint", AutoBindAttribute.InitState.NotInit, true)]
	public RedPointComponent m_redComp2;

	[AutoBind("./RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_previewRewardBtn;

	[AutoBind("./RewardButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_previewClickRewardImg;

	[AutoBind("./RewardButton/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_previewClickRewardCount;

	[AutoBind("./BGGroup/RewardGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_rewardTrans;

	[AutoBind("./BGGroup/BannerDummy/BannerDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_previewBGPrefabDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_previewBtn.AddClickListener(OnPreviewBtnClick);
		m_previewRewardBtn.AddClickListener(OnPreviewRewardBtnClick);
	}

	public void SetPreviewClickReward(ConfigDataBackFlowActivity _1, int _1)
	{
		m_previewRewardBtn.SetActiveSafely(_1: false);
		m_stateCtrl.SetToUIStateExtra("Normal");
		ConfigDataBackFlowHeadlinesItemInfo configDataBackFlowHeadlinesItemInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowHeadlinesItemInfo(_1);
		if (configDataBackFlowHeadlinesItemInfo == null)
		{
			Debug.LogError("BackFlowHeadlinesItemInfo not found: " + _1);
			return;
		}
		if (!GameStaticVar.gamePlayer._0024ihD(_1, out var _))
		{
			m_previewRewardBtn.SetActiveSafely(_1: false);
		}
		else
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataBackFlowHeadlinesItemInfo.Reward, out var _3);
			if (_3 == null || _3.Count < 1)
			{
				Debug.LogError("ConvertDropIdToBagItemBase failed: " + configDataBackFlowHeadlinesItemInfo.Reward);
			}
			else
			{
				UIUtility.SetItemIcon(m_previewClickRewardImg, _3.get_Item(0).ItemConfig.ID, _3.get_Item(0).ItemConfig.ItemType);
				m_previewClickRewardCount.SetTextSafely(_3.get_Item(0).m_count);
				m_previewRewardBtn.SetActiveSafely(_1: true);
			}
		}
		if (m_redComp1 != null)
		{
			m_redComp1._0024hpb(0, _1.ID, _1: false);
			m_redComp1._0024hpb(1, _1);
			m_redComp1._0024Fpb();
		}
		else if (m_redComp2 != null)
		{
			m_redComp2._0024hpb(0, _1.ID, _1: false);
			m_redComp2._0024hpb(1, _1);
			m_redComp1._0024Fpb();
		}
		if (m_previewBGPrefabDummy.childCount > 0)
		{
			UnityEngine.Object.Destroy(m_previewBGPrefabDummy.GetChild(0).gameObject);
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(configDataBackFlowHeadlinesItemInfo.BGImage);
		if ((bool)asset)
		{
			GameObjectUtility.CreateObject(asset, m_previewBGPrefabDummy);
		}
		m_recItemInfoId = _1;
		m_backFlowInfo = _1;
	}

	public void SetItemRewards(List<BagItem> _1)
	{
		if (null == m_rewardTrans || _1 == null || _1.Count <= 0)
		{
			return;
		}
		m_stateCtrl.SetToUIStateExtra("Reward", false, false);
		for (int i = 0; i < _1.Count; i++)
		{
			BagItem bagItem = _1.get_Item(i);
			if (i < m_rewardTrans.childCount)
			{
				m_rewardTrans.GetChild(i).gameObject.GetComponent<CommonItemIconUIController>().SetItemInfo(bagItem);
			}
			else
			{
				CommonItemIconUIController.CreateItemIcon(m_rewardTrans, bagItem, true, true).RegisterDefaultItemClick();
			}
		}
		UIUtility.SetGameObjectChildrenActive(m_rewardTrans.gameObject, _1.Count);
	}

	private void OnPreviewBtnClick()
	{
		if (ActionOnRecActivityPreview != null)
		{
			ActionOnRecActivityPreview(m_backFlowInfo, m_recItemInfoId);
		}
	}

	private void OnPreviewRewardBtnClick()
	{
		if (ActionOnRecActivityPreviewReward != null)
		{
			ActionOnRecActivityPreviewReward(m_backFlowInfo, m_recItemInfoId);
		}
	}
}
