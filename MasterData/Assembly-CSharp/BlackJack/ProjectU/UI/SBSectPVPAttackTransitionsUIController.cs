using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectPVPAttackTransitionsUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void ShowTransUI(Action _1 = null)
	{
		gameObject.SetActiveSafely(_1: true);
		m_mainState.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public void CloseTransUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}
}
