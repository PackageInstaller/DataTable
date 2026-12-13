using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ImmediateDetailFuncItemUIController : UIControllerBase
{
	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./IconImage1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./NumText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText1;

	[AutoBind("./NumText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText2;

	[AutoBind("./IconImage1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_iconImage1;

	[AutoBind("./IconImage2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_iconImage2;

	[AutoBind("./IconImage2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text2;

	public FuncItemInfo FunInfo { get; private set; }

	public void ShowItem(FuncItemInfo _1)
	{
		FunInfo = _1;
		m_titleText.text = _1.m_showNameStr;
		m_numText1.text = _1.m_curValue.ToString();
		m_numText2.text = _1.m_aimValue.ToString();
		if (_1.m_functionType == GameFunctionType.GameFunctionType_EquipEnhance)
		{
			m_numText1.text = "+" + (_1.m_curValue - 1);
			m_numText2.text = "+" + (_1.m_aimValue - 1);
		}
		ImmediateGradeUtils.SetELvState(m_text, _1.m_evaluateLv);
		m_iconImage1.SetActiveSafely(_1.m_showEvaluateLv);
		m_iconImage2.SetActiveSafely(_1.m_showEvaluateLv);
		ImmediateGradeUtils.SetELvState(m_text2, _1.m_nextEvaluateLv);
	}
}
