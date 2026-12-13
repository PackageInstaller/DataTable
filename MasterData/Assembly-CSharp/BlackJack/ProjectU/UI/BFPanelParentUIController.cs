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

	protected void AddConfigInfo(BackFlowClientType _1, Type _1)
	{
		if (m_panelConfig == null)
		{
			m_panelConfig = new Dictionary<BackFlowClientType, Type>();
		}
		m_panelConfig.set_Item(_1, _1);
	}

	public void OpenInfo(ConfigDataBackFlowActivity _1)
	{
		if (_1 == null)
		{
			return;
		}
		BFPanelBaseUIController activityPanel = GetActivityPanel(_1);
		if (null != activityPanel)
		{
			activityPanel.OpenInfo(_1);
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

	public void UpdateInfo(ConfigDataBackFlowActivity _1)
	{
		BFPanelBaseUIController activityPanel = GetActivityPanel(_1, _1: false);
		if (null != activityPanel)
		{
			activityPanel.UpdateInfo(_1);
		}
	}

	public void CloseInfo(ConfigDataBackFlowActivity _1)
	{
		BFPanelBaseUIController activityPanel = GetActivityPanel(_1, _1: false);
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

	private BFPanelBaseUIController GetActivityPanel(ConfigDataBackFlowActivity _1, bool _1 = true)
	{
		if (_1 == null)
		{
			return null;
		}
		bool flag = m_panelConfig.ContainsKey(_1.ActivityClientType);
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			BFPanelBaseUIController bFPanelBaseUIController = ((null != child) ? child.GetComponent<BFPanelBaseUIController>() : null);
			if (null != bFPanelBaseUIController && bFPanelBaseUIController.ActivityInfo == _1)
			{
				return bFPanelBaseUIController;
			}
		}
		if ((_1 && _1 != null) & flag)
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(_1.Image);
			GameObject gameObject = ((asset != null) ? GameObjectInstanteUtil.Instantiate(asset, transform) : null);
			BFPanelBaseUIController bFPanelBaseUIController2 = ((gameObject != null) ? (gameObject.AddComponent(m_panelConfig.get_Item(_1.ActivityClientType)) as BFPanelBaseUIController) : null);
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

	private void OnPanelItemClick(ConfigDataBackFlowActivity _1, ActivityParam _1)
	{
		if (EventPanelItemClickCb != null)
		{
			EventPanelItemClickCb(_1, _1);
		}
	}

	private void OnPanelExplainClick(ConfigDataBackFlowActivity _1)
	{
		if (EventPanelExplainClickCb != null)
		{
			EventPanelExplainClickCb(_1);
		}
	}

	private void OnTaskMissionClick(ConfigDataBackFlowActivity _1, int _1)
	{
		if (EventOnTaskMissionClick != null)
		{
			EventOnTaskMissionClick(_1, _1);
		}
	}

	private void OnTaskScoreItemClick(ConfigDataBackFlowActivity _1, int _1)
	{
		if (EventOnTaskScoreItemClick != null)
		{
			EventOnTaskScoreItemClick(_1, _1);
		}
	}
}
