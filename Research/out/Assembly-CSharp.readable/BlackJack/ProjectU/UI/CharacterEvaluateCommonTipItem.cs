using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterEvaluateCommonTipItem : UIControllerBase
{
	[AutoBind("./Self", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCur;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCur;

	[AutoBind("./RecommendValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtNext;

	public void Show(CharacterUtil.EvaluateLv p1, int p2, int p3)
	{
		CharacterEvaluateTipUIController.SetELvState(m_stateCur, p1);
		m_txtCur.text = p2.ToString();
		m_txtNext.text = p3.ToString();
	}
}
