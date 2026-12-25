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

	public void Show(ConfigDataChasmNodeInfo p1, bool p2 = true)
	{
		m_nodeConfig = p1;
		m_stateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
		if (p2)
		{
			m_scroll.verticalNormalizedPosition = 1f;
		}
		int num = p1?.NodeParam.Count ?? 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int p3 = 0;
		int num5 = 0;
		List<string> list = new List<string>(4);
		for (int i = 0; i < num; i++)
		{
			ConfigDataChasmNodeInfo configDataChasmNodeInfo = ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(p1.NodeParam.get_Item(i));
			if (configDataChasmNodeInfo == null)
			{
				continue;
			}
			if (configDataChasmNodeInfo.NodeType == ChasmNodeType.ChasmNodeType_BossReward)
			{
				((ChasmBossPanelItemUIInterface)GetSubItemByConfig<ChasmBossMissionItemUIController>(num3++, configDataChasmNodeInfo.NodeType)).UpdateNode(ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(p1.NodeParam.get_Item(i)), (Action<ConfigDataChasmNodeInfo>)OnGotoBtnClick);
			}
			else if (configDataChasmNodeInfo.NodeType == ChasmNodeType.ChasmNodeType_Reward)
			{
				((ChasmBossPanelItemUIInterface)GetSubItemByConfig<ChasmIntelligenceItemUIController>(num3++, configDataChasmNodeInfo.NodeType)).UpdateNode(ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(p1.NodeParam.get_Item(i)), (Action<ConfigDataChasmNodeInfo>)OnRewardBtnClick);
			}
			if (ChasmUIUtil.GetNodeInfo(p1.NodeParam.get_Item(i)) is ChasmNodeOfBossBase chasmNodeOfBossBase)
			{
				num4++;
				if (!string.IsNullOrEmpty(chasmNodeOfBossBase._0024Yid()))
				{
					num2++;
					list.Add(chasmNodeOfBossBase._0024Yid());
				}
				if (configDataChasmNodeInfo.DropId != 0)
				{
					bool p4 = ChasmUIUtil.CanNodeGetReward(configDataChasmNodeInfo.ID, out p3);
					GetSubItemByConfig<ChasmBossRewardItemUIController>(num3++, ChasmNodeType.ChasmNodeType_Reward).UpdateBossRewardNode(configDataChasmNodeInfo, OnRewardBtnClick, num2 >= num4, p4);
					num5++;
				}
			}
			num5++;
		}
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_itemParent, num5);
		GuildNetworkUtil.GetUserSummaryList(list, OnGetUserSummaryBack);
	}

	private void OnGetUserSummaryBack(bool p1, List<UserSummary> p2)
	{
		if (p2 == null || p2.Count < 1)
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
				UserSummary userSummary = p2.Find((UserSummary userSummary2) => userSummary2.UserId == bossInfo._0024Yid());
				if (userSummary != null)
				{
					component.UpdateNodeBossName(userSummary.Name);
				}
			}
		}
	}

	private T GetSubItemByConfig<T>(int p1, ChasmNodeType p2) where T : Component, ChasmBossPanelItemUIInterface
	{
		for (int i = p1; i < m_itemParent.transform.childCount; i++)
		{
			T component = m_itemParent.transform.GetChild(i).GetComponent<T>();
			if (null != component)
			{
				component.transform.SetSiblingIndex(p1);
				return component;
			}
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate((p2 == ChasmNodeType.ChasmNodeType_BossReward) ? m_item : m_rewardItem, m_itemParent.transform, p3: false);
		gameObject.transform.SetSiblingIndex(p1);
		return gameObject.GetOrAddComponent<T>();
	}

	private void OnRewardBtnClick(ConfigDataChasmNodeInfo p1)
	{
		if (EventOnGetRewardBtnClick != null)
		{
			EventOnGetRewardBtnClick(p1);
		}
	}

	private void OnGotoBtnClick(ConfigDataChasmNodeInfo p1)
	{
		if (EventOnBossGotoBtnClick != null)
		{
			EventOnBossGotoBtnClick(p1);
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
