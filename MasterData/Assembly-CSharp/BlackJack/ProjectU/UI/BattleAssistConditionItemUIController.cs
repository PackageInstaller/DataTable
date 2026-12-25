using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class BattleAssistConditionItemUIController : BattleAssistConditionBaseItemUIController
{
	[AutoBind("./SelectState", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_activeUIState;

	public void SetConditionActiveState(bool p1, bool p2)
	{
		if (p1)
		{
			if (p2 || m_activeUIState.GetCurrentUIState().StateName == "Deactive")
			{
				m_activeUIState.SetToUIStateExtra("ActiveWithEffect");
			}
			else
			{
				m_activeUIState.SetToUIStateExtra("Active");
			}
		}
		else
		{
			m_activeUIState.SetToUIStateExtra("Deactive", p2: true, p3: false);
		}
	}
}
