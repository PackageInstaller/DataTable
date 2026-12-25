using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class OperateBackFlowUIController : UIControllerBase
{
	private ConfigDataBackFlowActivity m_curSelectInfo;

	private BFBtnParentUIController m_buttonParentCtrl;

	private BFPanelParentUIController m_panelParentCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_buttonParent;

	[AutoBind("./Detail/PaperGroup/BannerGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_panelParent;

	public event Action<ConfigDataBackFlowActivity, ActivityParam> EventPanelItemClickCb;

	public event Action<ConfigDataBackFlowActivity> EventPanelActivityBtnClickCb;

	public event Action<ConfigDataBackFlowActivity> EventPanelExplainBtnClickCb;

	public event Action<ConfigDataBackFlowActivity, int> EventPanelTaskItemClickCb;

	public event Action<ConfigDataBackFlowActivity, int> EventPanelTaskScoreClickCb;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_buttonParentCtrl = m_buttonParent.gameObject.AddComponent<BFBtnParentUIController>();
		m_buttonParentCtrl.EventToggleBtnClickCb += EventToggleBtnClickCbInfo;
		m_panelParentCtrl = m_panelParent.gameObject.AddComponent<BFPanelParentUIController>();
		m_panelParentCtrl.EventPanelItemClickCb += OnPanelItemClick;
		m_panelParentCtrl.EventPanelExplainClickCb += OnPanelExplainBtnClick;
		m_panelParentCtrl.EventOnTaskScoreItemClick += OnPanelTaskScoreClick;
		m_panelParentCtrl.EventOnTaskMissionClick += OnPanelTaskItemClick;
	}

	public void SetToShowState()
	{
		m_stateCtrl.SetToUIStateExtra("Show");
	}

	public void UpdateAllInfos(List<ConfigDataBackFlowActivity> p1)
	{
		m_buttonParentCtrl.UpdateAllInfos(p1);
		m_curSelectInfo = null;
		if (p1 != null && p1.Count > 0)
		{
			EventToggleBtnClickCbInfo(p1.get_Item(0));
		}
		else
		{
			CloseAllPanels();
		}
	}

	public void SelectInfo(ConfigDataBackFlowActivity p1)
	{
		if (m_curSelectInfo != p1)
		{
			m_curSelectInfo = p1;
			m_buttonParentCtrl.UpdateInfo(p1);
			m_buttonParentCtrl.SetSelectState(p1);
			m_panelParentCtrl.OpenInfo(p1);
		}
	}

	public void UpdateInfo(ConfigDataBackFlowActivity p1)
	{
		if (m_curSelectInfo == p1)
		{
			m_buttonParentCtrl.UpdateInfo(p1);
			m_panelParentCtrl.UpdateInfo(p1);
		}
	}

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	private void CloseAllPanels()
	{
		m_panelParentCtrl.CloseAll();
	}

	private void EventToggleBtnClickCbInfo(ConfigDataBackFlowActivity p1)
	{
		if (EventPanelActivityBtnClickCb != null)
		{
			EventPanelActivityBtnClickCb(p1);
		}
	}

	private void OnPanelItemClick(ConfigDataBackFlowActivity p1, ActivityParam p2)
	{
		if (EventPanelItemClickCb != null)
		{
			EventPanelItemClickCb(p1, p2);
		}
	}

	private void OnPanelExplainBtnClick(ConfigDataBackFlowActivity p1)
	{
		if (EventPanelExplainBtnClickCb != null)
		{
			EventPanelExplainBtnClickCb(p1);
		}
	}

	private void OnPanelTaskItemClick(ConfigDataBackFlowActivity p1, int p2)
	{
		if (EventPanelTaskItemClickCb != null)
		{
			EventPanelTaskItemClickCb(p1, p2);
		}
	}

	private void OnPanelTaskScoreClick(ConfigDataBackFlowActivity p1, int p2)
	{
		if (EventPanelTaskScoreClickCb != null)
		{
			EventPanelTaskScoreClickCb(p1, p2);
		}
	}
}
