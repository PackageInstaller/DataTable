using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class LianYaoEntryMainUIController : UIControllerBase
{
	public CommonUIStateController m_mainUIState;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_returnBtn;

	[AutoBind("./Detail/ButtonGroup/StartButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_startGameBtn;

	[AutoBind("./Detail/ButtonGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_gameIntroBtn;

	[AutoBind("./Detail/ButtonGroup1/StartButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bookBtn;

	[AutoBind("./Detail/ButtonGroup1/RankButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankBtn;

	[AutoBind("./Detail/ButtonGroup/StartButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_startGameRedMark;

	[AutoBind("./Detail/ButtonGroup/ExplainButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_explainRedMark;

	[AutoBind("./Detail/ButtonGroup1/RankButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rankRedMark;

	[AutoBind("./Detail/ButtonGroup1/StartButton", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_bookRedPointComponent;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState = GetComponent<CommonUIStateController>();
		m_startGameRedMark.transform.localScale = new Vector3(0f, 0f, 0f);
		m_explainRedMark.transform.localScale = new Vector3(0f, 0f, 0f);
		m_rankRedMark.transform.localScale = new Vector3(0f, 0f, 0f);
	}

	public UIProcess ShowMainUI(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}
}
