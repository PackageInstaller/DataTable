using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerBuffPanelItemController : UIControllerBase
{
	private bool m_isUnlock;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateController;

	[AutoBind("./LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	public int Level { get; set; }

	public string DescStr { get; set; }

	public int UnlockLevel { get; set; }

	public void UpdateBuffItem(int _1, int _1, int _1, string _1, int _1)
	{
		Level = _1;
		DescStr = _1;
		UnlockLevel = _1;
		m_isUnlock = _1 >= _1;
		bool flag = _1 == _1;
		UpdateButtonState(flag);
		m_levelText.text = _1.ToString();
	}

	public void UpdateButtonState(bool _1)
	{
		CommonUIStateController stateController = m_stateController;
		string text;
		if (m_isUnlock)
		{
			text = (_1 ? "Selected" : "Normal");
		}
		else
		{
			text = (_1 ? "Lock" : "Grey");
		}
		stateController.SetToUIStateExtra(text);
	}
}
