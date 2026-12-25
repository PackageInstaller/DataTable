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

	public void Init(bool p1, int p2)
	{
		m_isReadOnly = p1;
		GameObject gameObject = (p1 ? m_scrollViewOutBattle : m_scrollViewInBattle);
		GameObject p3 = ((!p1) ? m_scrollViewOutBattle : m_scrollViewInBattle);
		gameObject.SetActiveSafely(p2: true);
		p3.SetActiveSafely(p2: false);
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
		}, p1, p2);
	}

	public UIProcess ShowMainUI(bool p1)
	{
		string text = (m_isReadOnly ? "Show1" : "Show");
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainState, p1 ? text : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshUI(int p1)
	{
		m_currentStrategyScrollViewUI.RefreshUI(p1);
	}
}
