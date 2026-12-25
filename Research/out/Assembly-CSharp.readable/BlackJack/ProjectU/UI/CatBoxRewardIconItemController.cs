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
		m_catBoxItemIconState.SetToUIStateExtra("Hold", p2: true);
	}

	public void PlayShowCloseProcess(Action<bool> p1)
	{
		m_catBoxItemIconState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			m_catBoxItemIconState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag2) =>
			{
				if (p1 != null)
				{
					p1(obj: true);
				}
			});
		});
	}
}
