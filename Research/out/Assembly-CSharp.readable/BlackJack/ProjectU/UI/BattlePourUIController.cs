using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class BattlePourUIController : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState.SetActiveSafely(p2: false);
	}

	public void ShowBattleCondition(Action p1)
	{
		m_mainUIState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			m_mainUIState.SetActiveSafely(p2: false);
			if (p1 != null)
			{
				p1();
			}
		});
	}
}
