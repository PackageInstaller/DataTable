using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class BattleBloodItemCtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./State", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	public void Gray(bool p1)
	{
		m_mainStateCtrl.SetToUIStateExtra(p1 ? "Gray" : "Normal", p2: true);
		gameObject.SetActiveSafely(p2: true);
	}

	public void Show()
	{
		m_state.SetToUIStateExtra("Show", p2: false, p3: true, ShowEnd);
	}

	private void ShowEnd(bool p1)
	{
		if (p1)
		{
			Gray(p1: true);
		}
	}
}
