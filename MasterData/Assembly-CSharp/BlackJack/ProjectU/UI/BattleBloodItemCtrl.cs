using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class BattleBloodItemCtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./State", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	public void Gray(bool _1)
	{
		m_mainStateCtrl.SetToUIStateExtra(_1 ? "Gray" : "Normal", true);
		gameObject.SetActiveSafely(_1: true);
	}

	public void Show()
	{
		m_state.SetToUIStateExtra("Show", _1: false, _1: true, ShowEnd);
	}

	private void ShowEnd(bool _1)
	{
		if (_1)
		{
			Gray(_1: true);
		}
	}
}
