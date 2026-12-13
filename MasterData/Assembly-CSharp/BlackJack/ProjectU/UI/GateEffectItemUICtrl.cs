using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GateEffectItemUICtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lockState;

	[AutoBind("./Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Text03", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_effectText;

	public void SetInfo(bool _1, int _1, string _1, bool _1 = false)
	{
		m_levelText.SetTextSafely(_1);
		m_effectText.SetTextSafely(_1);
		CommonUIStateController lockState = m_lockState;
		string text;
		if (_1)
		{
			text = "Select";
		}
		else
		{
			text = (_1 ? "Gray" : "Normal");
		}
		lockState.SetToUIStateExtra(text);
	}
}
