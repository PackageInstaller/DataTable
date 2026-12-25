using System;

namespace BlackJack.ProjectU.UI;

public class BlackLoadingUIController : NormalLoadingUIController
{
	public override void ShowLoadingUI(Action<bool> p1, object p2 = null, object p3 = null)
	{
		m_root.SetActiveSafely(p2: true);
		m_showUIState.SetToUIStateExtra("Dark", p2: true);
		m_mainUIState.SetToUIStateExtra("Show", p2: false, p3: false, p1);
	}
}
