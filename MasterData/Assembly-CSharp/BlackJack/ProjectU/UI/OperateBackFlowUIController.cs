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

	public void UpdateAllInfos(List<ConfigDataBackFlowActivity> _1)
	{
		m_buttonParentCtrl.UpdateAllInfos(_1);
		m_curSelectInfo = null;
		if (_1 != null && _1.Count > 0)
		{
			EventToggleBtnClickCbInfo(_1.get_Item(0));
		}
		else
		{
			CloseAllPanels();
		}
	}

	public void SelectInfo(ConfigDataBackFlowActivity _1)
	{
		if (m_curSelectInfo != _1)
		{
			m_curSelectInfo = _1;
			m_buttonParentCtrl.UpdateInfo(_1);
			m_buttonParentCtrl.SetSelectState(_1);
			m_panelParentCtrl.OpenInfo(_1);
		}
	}

	public void UpdateInfo(ConfigDataBackFlowActivity _1)
	{
		if (m_curSelectInfo == _1)
		{
			m_buttonParentCtrl.UpdateInfo(_1);
			m_panelParentCtrl.UpdateInfo(_1);
		}
	}

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	private void CloseAllPanels()
	{
		m_panelParentCtrl.CloseAll();
	}

	private void EventToggleBtnClickCbInfo(ConfigDataBackFlowActivity _1)
	{
		if (EventPanelActivityBtnClickCb != null)
		{
			EventPanelActivityBtnClickCb(_1);
		}
	}

	private void OnPanelItemClick(ConfigDataBackFlowActivity _1, ActivityParam _1)
	{
		if (EventPanelItemClickCb != null)
		{
			EventPanelItemClickCb(_1, _1);
		}
	}

	private void OnPanelExplainBtnClick(ConfigDataBackFlowActivity _1)
	{
		if (EventPanelExplainBtnClickCb != null)
		{
			EventPanelExplainBtnClickCb(_1);
		}
	}

	private void OnPanelTaskItemClick(ConfigDataBackFlowActivity _1, int _1)
	{
		if (EventPanelTaskItemClickCb != null)
		{
			EventPanelTaskItemClickCb(_1, _1);
		}
	}

	private void OnPanelTaskScoreClick(ConfigDataBackFlowActivity _1, int _1)
	{
		if (EventPanelTaskScoreClickCb != null)
		{
			EventPanelTaskScoreClickCb(_1, _1);
		}
	}
}
