using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class SlideObj : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	public void SetSelect(bool _1)
	{
		m_stateCtrl.SetToUIStateExtra(_1 ? "Normal" : "Grey");
	}
}
