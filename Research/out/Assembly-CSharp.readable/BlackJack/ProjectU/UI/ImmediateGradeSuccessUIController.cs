using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ImmediateGradeSuccessUIController : UIControllerBase
{
	public StaticActor m_actor;

	public List<FuncItemInfo> m_funcLst = new List<FuncItemInfo>();

	public GameObjectPool<ImmediateGradeSuccessItemUIController> m_pool = new GameObjectPool<ImmediateGradeSuccessItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Detail/GetScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/GetScrollView/Viewport/Content/Info1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_info1;

	public UIProcess CreateUIState(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowItem(StaticActor p1, List<FuncItemInfo> p2)
	{
		m_actor = p1;
		m_funcLst.Clear();
		m_funcLst.AddRange(p2);
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.Setup(m_info1.gameObject, m_content);
		m_info1.SetActiveSafely(p2: false);
	}

	private void ShowInternal()
	{
		m_pool.Deactive();
		foreach (FuncItemInfo item in m_funcLst)
		{
			bool p = false;
			m_pool.Allocate(out p).ShowItem(item);
		}
	}
}
