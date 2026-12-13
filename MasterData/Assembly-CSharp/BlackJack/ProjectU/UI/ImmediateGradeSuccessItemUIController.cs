using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ImmediateGradeSuccessItemUIController : UIControllerBase
{
	[AutoBind("./SkillText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillText;

	[AutoBind("./BeforeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_beforeText;

	[AutoBind("./AfterText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_afterText;

	public void ShowItem(FuncItemInfo _1)
	{
		m_skillText.text = _1.m_showNameStr;
		m_beforeText.text = _1.m_curValue.ToString();
		m_afterText.text = _1.m_aimValue.ToString();
		if (_1.m_functionType == GameFunctionType.GameFunctionType_EquipEnhance)
		{
			m_beforeText.text = "+" + (_1.m_curValue - 1);
			m_afterText.text = "+" + (_1.m_aimValue - 1);
		}
	}
}
