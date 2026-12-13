using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class AutoBattleNotRecommendMsgBoxUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUiState;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bGButton;

	[AutoBind("./Detail/ButtonGroup/RestartButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelButton;

	[AutoBind("./Detail/ButtonGroup/QuitButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_okButton;

	[AutoBind("./Detail/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_textUIState;

	public UIProcess ShowMainUI(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUiState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void SetTipsUI(BattleAutoPlayType _1)
	{
		switch (_1)
		{
		case BattleAutoPlayType.BattleAutoPlayType_TipsTrasureBox:
			m_textUIState.SetToUIStateExtra("Hide", true);
			break;
		case BattleAutoPlayType.BattleAutoPlayType_TipsHradLevel:
			m_textUIState.SetToUIStateExtra("Difficult", true);
			break;
		case BattleAutoPlayType.BattleAutoPlayType_TipsSpecialLevel:
			m_textUIState.SetToUIStateExtra("Special", true);
			break;
		}
	}
}
