using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiChallengeLevelItemUIController : UIControllerBase
{
	private int m_level;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_selectBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectUIStateCtrl;

	[AutoBind("./LevelTextGroup/LevelNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	private const string SelectedStateName = "Selected";

	private const string UnselectedStateName = "Unselected";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void RefreshView(int p1)
	{
		m_level = p1;
		m_levelText.text = p1.ToString();
	}

	public void SetSelected(bool p1)
	{
		m_selectUIStateCtrl.SetToUIStateExtra(p1 ? "Selected" : "Unselected");
	}

	public int GetLevel()
	{
		return m_level;
	}
}
