using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AttackForceGetProgressDetailItemUICtrl : UIControllerBase
{
	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moraleRange;

	[AutoBind("./ValueText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_forceGet;

	public void SetInfo(int p1, int p2, int p3)
	{
		string p4 = $"{p1}-{p2}";
		m_moraleRange.SetTextSafely(p4);
		m_forceGet.SetTextSafely($"{p3:+#;-#;0}");
	}
}
