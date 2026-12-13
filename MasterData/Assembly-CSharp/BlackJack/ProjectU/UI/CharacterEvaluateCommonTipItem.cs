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

	public void Show(CharacterUtil.EvaluateLv _1, int _1, int _1)
	{
		CharacterEvaluateTipUIController.SetELvState(m_stateCur, _1);
		m_txtCur.text = _1.ToString();
		m_txtNext.text = _1.ToString();
	}
}
