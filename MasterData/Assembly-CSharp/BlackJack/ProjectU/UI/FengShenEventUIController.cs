using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FengShenEventUIController : UIControllerBase
{
	private GameObjectPool<FengShenEventItemUIController> m_eventItemPool = new GameObjectPool<FengShenEventItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_eventRoot;

	[AutoBind("./Detail/ScrollView/Viewport/Content/DescriptionGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_evnetItemObj;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBgButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<FengShenEventItemUIController>(m_evnetItemObj);
		m_eventItemPool.Setup(m_evnetItemObj, m_eventRoot);
		m_evnetItemObj.SetActive(value: false);
	}

	public void CleanComponent()
	{
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(int _1, List<int> _1)
	{
		m_eventItemPool.Deactive();
		bool _2 = false;
		m_eventItemPool.Allocate(out _2).UpdateEffectGroupItem(_1);
	}
}
