using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class CatBoxRewardIconItemController : UIControllerBase
{
	[AutoBind("./CatBoxAni", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_catBoxItemIconState;

	public void SetToHold()
	{
		m_catBoxItemIconState.SetToUIStateExtra("Hold", true);
	}

	public void PlayShowCloseProcess(Action<bool> _1)
	{
		m_catBoxItemIconState.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			m_catBoxItemIconState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
			{
				if (_1 != null)
				{
					_1(obj: true);
				}
			});
		});
	}
}
