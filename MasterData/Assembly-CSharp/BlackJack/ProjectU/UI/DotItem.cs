using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class DotItem : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_State;

	public void SetCurrent(bool _1)
	{
		if (_1)
		{
			m_State.SetToUIStateExtra("Activate", true);
		}
		else
		{
			m_State.SetToUIStateExtra("Inactivate", true);
		}
	}
}
