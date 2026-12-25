using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class LoginVideoSelectUICtrl : UIControllerBase
{
	private LoginVideoToggleBtnCtrl m_topicCtrl;

	private LoginVideoToggleBtnCtrl m_topicCtrl2;

	public Action<int> ActionOnToggleClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Detail/Video/Topic", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_topic;

	[AutoBind("./Detail/Video/Topic (1)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_topic2;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_topicCtrl = m_topic.AddPrefabController<LoginVideoToggleBtnCtrl>();
		m_topicCtrl2 = m_topic2.AddPrefabController<LoginVideoToggleBtnCtrl>();
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(int[] p1, int p2)
	{
		m_topicCtrl.UpdateView(0, p1.GetValueSafely(0, 0), p2 == 0);
		m_topicCtrl.ActionOnToggleClick = ActionOnToggleClick;
		m_topicCtrl2.UpdateView(1, p1.GetValueSafely(1, 0), p2 == 1);
		m_topicCtrl2.ActionOnToggleClick = ActionOnToggleClick;
	}
}
