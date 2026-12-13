using System;

namespace BlackJack.ProjectU.UI;

public class BlackLoadingUIController : NormalLoadingUIController
{
	public override void ShowLoadingUI(Action<bool> _1, object _1 = null, object _1 = null)
	{
		m_root.SetActiveSafely(_1: true);
		m_showUIState.SetToUIStateExtra("Dark", true);
		m_mainUIState.SetToUIStateExtra("Show", _1: false, _1: false, _1);
	}
}
