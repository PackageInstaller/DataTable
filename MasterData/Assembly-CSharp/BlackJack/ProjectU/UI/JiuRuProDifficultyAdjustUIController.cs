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

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void ShowPanel(int _1, int _1)
	{
		m_curLevelText.SetTextSafely(_1);
		m_preLevelText.SetTextSafely(_1);
	}
}
