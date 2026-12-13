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

	public void SetInfo(int _1, int _1, int _1)
	{
		string text = $"{_1}-{_1}";
		m_moraleRange.SetTextSafely(text);
		m_forceGet.SetTextSafely($"{_1:+#;-#;0}");
	}
}
