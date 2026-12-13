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
		m_mainUIState.SetActiveSafely(_1: false);
	}

	public void ShowBattleCondition(Action _1)
	{
		m_mainUIState.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			m_mainUIState.SetActiveSafely(_1: false);
			if (_1 != null)
			{
				_1();
			}
		});
	}
}
