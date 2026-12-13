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

	public override void ShowLoadingUI(Action<bool> _1, object _1 = null, object _1 = null)
	{
		m_root.SetActiveSafely(_1: true);
		m_showUIState.SetToUIStateExtra("Normal", true);
		m_mainUIState.SetToUIStateExtra("Show", _1: false, _1: false, _1);
	}

	public override void HideLoadingUI(Action<bool> _1)
	{
		m_mainUIState.SetToUIStateExtra("Close", _1: false, _1: false, _1);
	}
}
