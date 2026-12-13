using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal class LevelToggleEx : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_toggleEx;

	[AutoBind("./TextItem", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_levelNameText;

	[AutoBind("./TextItemSelacted", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_lightLevelNameText;

	public bool isOn
	{
		get
		{
			return m_toggleEx.isOn;
		}
		set
		{
			m_toggleEx.isOn = value;
		}
	}
}
