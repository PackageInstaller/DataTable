using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BFPanelParentUIController : MonoBehaviour
{
	private Dictionary<BackFlowClientType, Type> m_panelConfig;

	public event Action<ConfigDataBackFlowActivity, int> EventOnTaskMissionClick;

	public event Action<ConfigDataBackFlowActivity, int> EventOnTaskScoreItemClick;

	public event Action<ConfigDataBackFlowActivity, ActivityParam> EventPanelItemClickCb;

	public event Action<ConfigDataBackFlowActivity> EventPanelExplainClickCb;

	private void Awake()
	{
		AddConfigInfo(BackFlowClientType.BackFlowClientType_Sign, typeof(BFPanelSignUIController));
		AddConfigInfo(BackFlowClientType.BackFlowClientType_Gift, typeof(BFPanelGiftUIController));
		AddConfigInfo(BackFlowClientType.BackFlowClientType_Task, typeof(BFPanelMissionUIController));
		AddConfigInfo(BackFlowClientType.BackFlowClientType_TaskThree, typeof(BFPanelMissionThreeUIController));
	}

	protected void AddConfigInfo(BackFlowClientType p1, Type p2)
	{
		if (m_panelConfig == null)
		{
			m_panelConfig = new Dictionary<BackFlowClientType, Type>();
		}
		m_panelConfig.set_Item(p1, p2);
	}

	public void OpenInfo(ConfigDataBackFlowActivity p1)
	{
		if (p1 == null)
		{
			return;
		}
		BFPanelBaseUIController activityPanel = GetActivityPanel(p1);
		if (null != activityPanel)
		{
			activityPanel.OpenInfo(p1);
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			BFPanelBaseUIController bFPanelBaseUIController = ((null != child) ? child.GetComponent<BFPanelBaseUIController>() : null);
			if (null != bFPanelBaseUIController && activityPanel != bFPanelBaseUIController)
			{
				bFPanelBaseUIController.CloseInfo();
			}
		}
	}

	public void UpdateInfo(ConfigDataBackFlowActivity p1)
	{
		BFPanelBaseUIController activityPanel = GetActivityPanel(p1, p2: false);
		if (null != activityPanel)
		{
			activityPanel.UpdateInfo(p1);
		}
	}

	public void CloseInfo(ConfigDataBackFlowActivity p1)
	{
		BFPanelBaseUIController activityPanel = GetActivityPanel(p1, p2: false);
		if (null != activityPanel)
		{
			activityPanel.CloseInfo();
		}
	}

	public void CloseAll()
	{
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			BFPanelBaseUIController bFPanelBaseUIController = ((null != child) ? child.GetComponent<BFPanelBaseUIController>() : null);
			if (null != bFPanelBaseUIController)
			{
				bFPanelBaseUIController.CloseInfo();
			}
		}
	}

	private BFPanelBaseUIController GetActivityPanel(ConfigDataBackFlowActivity p1, bool p2 = true)
	{
		if (p1 == null)
		{
			return null;
		}
		bool flag = m_panelConfig.ContainsKey(p1.ActivityClientType);
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			BFPanelBaseUIController bFPanelBaseUIController = ((null != child) ? child.GetComponent<BFPanelBaseUIController>() : null);
			if (null != bFPanelBaseUIController && bFPanelBaseUIController.ActivityInfo == p1)
			{
				return bFPanelBaseUIController;
			}
		}
		if ((p2 && p1 != null) & flag)
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(p1.Image);
			GameObject gameObject = ((asset != null) ? GameObjectInstanteUtil.Instantiate(asset, transform) : null);
			BFPanelBaseUIController bFPanelBaseUIController2 = ((gameObject != null) ? (gameObject.AddComponent(m_panelConfig.get_Item(p1.ActivityClientType)) as BFPanelBaseUIController) : null);
			if (null != bFPanelBaseUIController2)
			{
				bFPanelBaseUIController2.m_onPanelItemClickCb = OnPanelItemClick;
				bFPanelBaseUIController2.m_onPanelExplainClickCb = OnPanelExplainClick;
				bFPanelBaseUIController2.m_onTaskScoreItemClick = OnTaskScoreItemClick;
				bFPanelBaseUIController2.m_onTaskMissionClick = OnTaskMissionClick;
			}
			return bFPanelBaseUIController2;
		}
		return null;
	}

	private void OnPanelItemClick(ConfigDataBackFlowActivity p1, ActivityParam p2)
	{
		if (EventPanelItemClickCb != null)
		{
			EventPanelItemClickCb(p1, p2);
		}
	}

	private void OnPanelExplainClick(ConfigDataBackFlowActivity p1)
	{
		if (EventPanelExplainClickCb != null)
		{
			EventPanelExplainClickCb(p1);
		}
	}

	private void OnTaskMissionClick(ConfigDataBackFlowActivity p1, int p2)
	{
		if (EventOnTaskMissionClick != null)
		{
			EventOnTaskMissionClick(p1, p2);
		}
	}

	private void OnTaskScoreItemClick(ConfigDataBackFlowActivity p1, int p2)
	{
		if (EventOnTaskScoreItemClick != null)
		{
			EventOnTaskScoreItemClick(p1, p2);
		}
	}
}
