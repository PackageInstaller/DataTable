using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SBSectDefenseStrategyUIController : UIControllerBase
{
	public bool m_isReadOnly;

	public DefenseStrategyScrollViewUI m_currentStrategyScrollViewUI;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/ItemScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_scrollViewInBattle;

	[AutoBind("./Detail/ItemScrollView1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_scrollViewOutBattle;

	public event Action<DefenseStrategyItemUICtrl> EventOnStrategyItemSelect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init(bool _1, int _1)
	{
		m_isReadOnly = _1;
		GameObject gameObject = (_1 ? m_scrollViewOutBattle : m_scrollViewInBattle);
		GameObject gameObject2 = ((!_1) ? m_scrollViewOutBattle : m_scrollViewInBattle);
		gameObject.SetActiveSafely(_1: true);
		gameObject2.SetActiveSafely(_1: false);
		m_currentStrategyScrollViewUI = gameObject.GetComponent<DefenseStrategyScrollViewUI>();
		if (m_currentStrategyScrollViewUI == null)
		{
			m_currentStrategyScrollViewUI = GameObjectUtility.AddControllerToGameObject<DefenseStrategyScrollViewUI>(gameObject);
		}
		m_currentStrategyScrollViewUI.Init((DefenseStrategyItemUICtrl obj) =>
		{
			if (EventOnStrategyItemSelect != null)
			{
				EventOnStrategyItemSelect(obj);
			}
		}, _1, _1);
	}

	public UIProcess ShowMainUI(bool _1)
	{
		string text = (m_isReadOnly ? "Show1" : "Show");
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainState, _1 ? text : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshUI(int _1)
	{
		m_currentStrategyScrollViewUI.RefreshUI(_1);
	}
}
