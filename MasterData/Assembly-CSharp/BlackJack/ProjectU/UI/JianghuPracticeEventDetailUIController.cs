using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeEventDetailUIController : UIControllerBase
{
	private JianghuPracticeEventDetailLeftPanelUIController m_leftPanelCtrl;

	private JianghuPracticeEventDetailRightPanelUIController m_rightPanelCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainState;

	[AutoBind("./LeftPanelGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_leftPanelGroup;

	[AutoBind("./RightPanelGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rightPanelGroup;

	[AutoBind("./ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_confirmDelegateButton;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_backToPreviousStateButton;

	[AutoBind("./BackButton1", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_skipButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_leftPanelCtrl = GameObjectUtility.AddControllerToGameObject<JianghuPracticeEventDetailLeftPanelUIController>(m_leftPanelGroup);
		m_rightPanelCtrl = GameObjectUtility.AddControllerToGameObject<JianghuPracticeEventDetailRightPanelUIController>(m_rightPanelGroup);
		m_leftPanelCtrl.EventOnActorIconClicked += OnActorIconClicked;
	}

	public UIProcess CreateUIProcess(string _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainState, _1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataCliqueChallengeEventInfo _1, JianghuPracticeDataModel _1)
	{
		m_leftPanelCtrl.UpdateView(_1, _1);
		m_rightPanelCtrl.UpdateView(_1);
	}

	public List<int> GetCurSelectedHeroGroup()
	{
		return m_leftPanelCtrl.GetCurSelectedHeroIds();
	}

	private void OnActorIconClicked(List<int> _1)
	{
		m_rightPanelCtrl.SwitchCondStatus(_1);
	}

	public void UnRegisterEvent()
	{
		m_leftPanelCtrl.UnRegisterEvent();
	}

	public void SetSkipButton(bool _1)
	{
		m_skipButton.SetActiveSafely(_1);
	}
}
