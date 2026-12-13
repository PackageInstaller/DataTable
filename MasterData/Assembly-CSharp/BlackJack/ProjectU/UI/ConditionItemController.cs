using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ConditionItemController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	public void UpdateText(string _1)
	{
		m_text.text = _1;
	}

	public void SwitchState(bool _1)
	{
		m_state.SetToUIStateExtra(_1 ? "Unlock" : "Lock");
	}
}
