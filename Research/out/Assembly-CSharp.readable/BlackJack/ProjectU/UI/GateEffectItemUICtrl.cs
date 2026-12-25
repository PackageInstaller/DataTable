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

	public void SetInfo(bool p1, int p2, string p3, bool p4 = false)
	{
		m_levelText.SetTextSafely(p2);
		m_effectText.SetTextSafely(p3);
		CommonUIStateController lockState = m_lockState;
		string p5;
		if (p4)
		{
			p5 = "Select";
		}
		else
		{
			p5 = (p1 ? "Gray" : "Normal");
		}
		lockState.SetToUIStateExtra(p5);
	}
}
