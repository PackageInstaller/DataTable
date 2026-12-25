using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class NormalLoadingUIController : LoadingUIController
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_showUIState;

	public override void ShowLoadingUI(Action<bool> p1, object p2 = null, object p3 = null)
	{
		m_root.SetActiveSafely(p2: true);
		m_showUIState.SetToUIStateExtra("Normal", p2: true);
		m_mainUIState.SetToUIStateExtra("Show", p2: false, p3: false, p1);
	}

	public override void HideLoadingUI(Action<bool> p1)
	{
		m_mainUIState.SetToUIStateExtra("Close", p2: false, p3: false, p1);
	}
}
