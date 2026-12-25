using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuProDifficultyAdjustUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/LevelGroup/Before/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_preLevelText;

	[AutoBind("./Detail/LevelGroup/After/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curLevelText;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.Active, false)]
	public ButtonEx m_backButton;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void ShowPanel(int p1, int p2)
	{
		m_curLevelText.SetTextSafely(p2);
		m_preLevelText.SetTextSafely(p1);
	}
}
