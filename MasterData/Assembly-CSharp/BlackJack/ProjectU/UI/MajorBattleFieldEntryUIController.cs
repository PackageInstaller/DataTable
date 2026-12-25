using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldEntryUIController : UIControllerBase
{
	[AutoBind("./Root/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_subTitleText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_panelState;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Root/StartButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_startButton;

	[AutoBind("./Root/MiddleGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./Root/TaskButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_missionButton;

	[AutoBind("./Root/CaiDanButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_anecdoteButton;

	[AutoBind("./Root/TaskButton", AutoBindAttribute.InitState.NotInit, false)]
	private RedPointComponent m_missionRedPoint;

	[AutoBind("./Root/CaiDanButton", AutoBindAttribute.InitState.NotInit, false)]
	private RedPointComponent m_anecdoteRedPoint;

	public UIProcess CreateShowPanelState(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void Refresh(string p1)
	{
		m_subTitleText.SetTextSafely(p1 ?? string.Empty);
		m_missionRedPoint._0024nPb();
		m_anecdoteRedPoint._0024nPb();
	}
}
