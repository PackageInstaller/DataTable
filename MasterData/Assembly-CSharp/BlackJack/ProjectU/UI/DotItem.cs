using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class DotItem : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_State;

	public void SetCurrent(bool p1)
	{
		if (p1)
		{
			m_State.SetToUIStateExtra("Activate", p2: true);
		}
		else
		{
			m_State.SetToUIStateExtra("Inactivate", p2: true);
		}
	}
}
