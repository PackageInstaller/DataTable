using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class BattleAssistConditionItemUIController : BattleAssistConditionBaseItemUIController
{
	[AutoBind("./SelectState", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_activeUIState;

	public void SetConditionActiveState(bool _1, bool _1)
	{
		if (_1)
		{
			if (_1 || m_activeUIState.GetCurrentUIState().StateName == "Deactive")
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
			m_activeUIState.SetToUIStateExtra("Deactive", true, false);
		}
	}
}
