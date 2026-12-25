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

	public void UpdateBuffItem(int p1, int p2, int p3, string p4, int p5)
	{
		Level = p2;
		DescStr = p4;
		UnlockLevel = p3;
		m_isUnlock = p1 >= p2;
		bool p6 = p5 == p2;
		UpdateButtonState(p6);
		m_levelText.text = p2.ToString();
	}

	public void UpdateButtonState(bool p1)
	{
		CommonUIStateController stateController = m_stateController;
		string p2;
		if (m_isUnlock)
		{
			p2 = (p1 ? "Selected" : "Normal");
		}
		else
		{
			p2 = (p1 ? "Lock" : "Grey");
		}
		stateController.SetToUIStateExtra(p2);
	}
}
