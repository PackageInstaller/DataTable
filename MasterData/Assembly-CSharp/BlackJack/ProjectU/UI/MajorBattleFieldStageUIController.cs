using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldStageUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_panelState;

	[AutoBind("./Root/MainGame/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_battleNameText;

	[AutoBind("./Root/Chat", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_chatGroup;

	[AutoBind("./Root/Chat/Caht/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_backgroundText;

	[AutoBind("./Root/FlagPanel/Team_01/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_teamNameAText;

	[AutoBind("./Root/FlagPanel/Team_02/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_teamNameBText;

	[AutoBind("./Root/FlagPanel/Goal/Text_02", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_targetText;

	[AutoBind("./Root/FlagPanel/Achievement/Icon/Num", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_achievementText;

	[AutoBind("./Root/LeftGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Root/TitleText/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./Root/StartButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_startButton;

	[AutoBind("./Root/FlagPanel/Achievement/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achievementButton;

	public UIProcess CreateShowPanelState(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void Refresh(ConfigDataMajorBattleFieldEntryInfo p1, int p2, int p3)
	{
		m_battleNameText.SetTextSafely(p1.BattleName);
		m_chatGroup.SetActiveSafely(!string.IsNullOrEmpty(p1.BackText));
		m_backgroundText.SetTextSafely(p1.BackText);
		m_teamNameAText.SetTextSafely(p1.TeamNameA);
		m_teamNameBText.SetTextSafely(p1.TeamNameB);
		m_targetText.SetTextSafely(p1.TargetText);
		m_achievementText.SetTextSafely(p2 + "/" + p3);
	}
}
