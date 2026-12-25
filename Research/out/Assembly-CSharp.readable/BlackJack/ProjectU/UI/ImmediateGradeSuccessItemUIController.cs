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

	public void ShowItem(FuncItemInfo p1)
	{
		m_skillText.text = p1.m_showNameStr;
		m_beforeText.text = p1.m_curValue.ToString();
		m_afterText.text = p1.m_aimValue.ToString();
		if (p1.m_functionType == GameFunctionType.GameFunctionType_EquipEnhance)
		{
			m_beforeText.text = "+" + (p1.m_curValue - 1);
			m_afterText.text = "+" + (p1.m_aimValue - 1);
		}
	}
}
