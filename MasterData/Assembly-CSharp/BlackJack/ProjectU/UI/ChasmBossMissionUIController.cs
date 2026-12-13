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

public class ChasmBossMissionUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scroll;

	[AutoBind("./Detail/ScrollView/Viewport/Content/InfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemParent;

	[AutoBind("./Detail/ScrollView/Viewport/Content/InfoGroup/Group1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item;

	[AutoBind("./Detail/ScrollView/Viewport/Content/InfoGroup/PartRoot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItem;

	public ConfigDataChasmNodeInfo m_nodeConfig { get; private set; }

	public event Action<ConfigDataChasmNodeInfo> EventOnBossGotoBtnClick;

	public event Action<ConfigDataChasmNodeInfo> EventOnGetRewardBtnClick;

	public event Action EventOnClose;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_item.AddComponent<ChasmBossMissionItemUIController>();
		m_closeBtn.onClick.AddListener(OnCloseBtnClick);
	}

	public void Show(ConfigDataChasmNodeInfo _1, bool _1 = true)
	{
		m_nodeConfig = _1;
		m_stateCtrl.SetToUIStateExtra("Show", false, false);
		if (_1)
		{
			m_scroll.verticalNormalizedPosition = 1f;
		}
		int num = _1?.NodeParam.Count ?? 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int _2 = 0;
		int num5 = 0;
		List<string> list = new List<string>(4);
		for (int i = 0; i < num; i++)
		{
			ConfigDataChasmNodeInfo configDataChasmNodeInfo = ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(_1.NodeParam.get_Item(i));
			if (configDataChasmNodeInfo == null)
			{
				continue;
			}
			if (configDataChasmNodeInfo.NodeType == ChasmNodeType.ChasmNodeType_BossReward)
			{
				((ChasmBossPanelItemUIInterface)GetSubItemByConfig<ChasmBossMissionItemUIController>(num3++, configDataChasmNodeInfo.NodeType)).UpdateNode(ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(_1.NodeParam.get_Item(i)), (Action<ConfigDataChasmNodeInfo>)OnGotoBtnClick);
			}
			else if (configDataChasmNodeInfo.NodeType == ChasmNodeType.ChasmNodeType_Reward)
			{
				((ChasmBossPanelItemUIInterface)GetSubItemByConfig<ChasmIntelligenceItemUIController>(num3++, configDataChasmNodeInfo.NodeType)).UpdateNode(ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(_1.NodeParam.get_Item(i)), (Action<ConfigDataChasmNodeInfo>)OnRewardBtnClick);
			}
			if (ChasmUIUtil.GetNodeInfo(_1.NodeParam.get_Item(i)) is ChasmNodeOfBossBase chasmNodeOfBossBase)
			{
				num4++;
				if (!string.IsNullOrEmpty(chasmNodeOfBossBase._0024Whd()))
				{
					num2++;
					list.Add(chasmNodeOfBossBase._0024Whd());
				}
				if (configDataChasmNodeInfo.DropId != 0)
				{
					bool flag = ChasmUIUtil.CanNodeGetReward(configDataChasmNodeInfo.ID, out _2);
					GetSubItemByConfig<ChasmBossRewardItemUIController>(num3++, ChasmNodeType.ChasmNodeType_Reward).UpdateBossRewardNode(configDataChasmNodeInfo, OnRewardBtnClick, num2 >= num4, flag);
					num5++;
				}
			}
			num5++;
		}
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_itemParent, num5);
		GuildNetworkUtil.GetUserSummaryList(list, OnGetUserSummaryBack);
	}

	private void OnGetUserSummaryBack(bool _1, List<UserSummary> _1)
	{
		if (_1 == null || _1.Count < 1)
		{
			return;
		}
		for (int i = 0; i < m_itemParent.transform.childCount; i++)
		{
			ChasmBossMissionItemUIController component = m_itemParent.transform.GetChild(i).GetComponent<ChasmBossMissionItemUIController>();
			if (!(null != component))
			{
				continue;
			}
			ChasmNodeOfBossBase bossInfo = ChasmUIUtil.GetNodeInfo(component.m_nodeConfig.ID) as ChasmNodeOfBossBase;
			if (bossInfo != null)
			{
				UserSummary userSummary = _1.Find((UserSummary userSummary2) => userSummary2.UserId == bossInfo._0024Whd());
				if (userSummary != null)
				{
					component.UpdateNodeBossName(userSummary.Name);
				}
			}
		}
	}

	private T GetSubItemByConfig<T>(int _1, ChasmNodeType _1) where T : Component, ChasmBossPanelItemUIInterface
	{
		for (int i = _1; i < m_itemParent.transform.childCount; i++)
		{
			T component = m_itemParent.transform.GetChild(i).GetComponent<T>();
			if (null != component)
			{
				component.transform.SetSiblingIndex(_1);
				return component;
			}
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate((_1 == ChasmNodeType.ChasmNodeType_BossReward) ? m_item : m_rewardItem, m_itemParent.transform, _1: false);
		gameObject.transform.SetSiblingIndex(_1);
		return gameObject.GetOrAddComponent<T>();
	}

	private void OnRewardBtnClick(ConfigDataChasmNodeInfo _1)
	{
		if (EventOnGetRewardBtnClick != null)
		{
			EventOnGetRewardBtnClick(_1);
		}
	}

	private void OnGotoBtnClick(ConfigDataChasmNodeInfo _1)
	{
		if (EventOnBossGotoBtnClick != null)
		{
			EventOnBossGotoBtnClick(_1);
		}
	}

	private void OnCloseBtnClick()
	{
		m_stateCtrl.SetToUIStateExtra("Close");
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}
}
