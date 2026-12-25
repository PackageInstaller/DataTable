using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectMoraleLevelGroupUI : UIControllerBase
{
	[AutoBind("./IconImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_forceText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	public void RefreshUI(int p1)
	{
		if (p1 < 0)
		{
			m_forceText.text = $"{p1.ToString()}";
		}
		else
		{
			m_forceText.text = $"+{p1.ToString()}";
		}
	}
}
