using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SpringMusicResultUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickButton;

	[AutoBind("./ResultPanel/TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_titleStateGroup;

	[AutoBind("./ResultPanel/Level/Level", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_difficultyStateGroup;

	[AutoBind("./ResultPanel/Level/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./ResultPanel/List/SSR/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtExcellent;

	[AutoBind("./ResultPanel/List/SR/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPerfect;

	[AutoBind("./ResultPanel/List/R/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtGood;

	[AutoBind("./ResultPanel/List/Miss/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtMiss;

	[AutoBind("./ResultPanel/ResultGroup/Item1/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtMaxCombo;

	[AutoBind("./ResultPanel/ResultGroup/Item2/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtScore;

	[AutoBind("./ResultPanel/ResultGroup/Item3/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtBestScore;

	[AutoBind("./ResultPanel/ButtonGroup/RetreatButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quitButton;

	[AutoBind("./ResultPanel/ButtonGroup/AgainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_retryButton;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public UIProcess CreateShowUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateHideUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void SetTitle(MusicalEvaluateType p1)
	{
		switch (p1)
		{
		case MusicalEvaluateType.MusicalEvaluateType_Excellent:
			m_titleStateGroup.SetToUIStateExtra("SSR");
			break;
		case MusicalEvaluateType.MusicalEvaluateType_Perfect:
			m_titleStateGroup.SetToUIStateExtra("SR");
			break;
		case MusicalEvaluateType.MusicalEvaluateType_Good:
			m_titleStateGroup.SetToUIStateExtra("R");
			break;
		case MusicalEvaluateType.MusicalEvaluateType_Miss:
			m_titleStateGroup.SetToUIStateExtra("R");
			break;
		}
		m_titleStateGroup.transform.Find("SSR").gameObject.SetActiveSafely(p1 == MusicalEvaluateType.MusicalEvaluateType_Excellent);
		m_titleStateGroup.transform.Find("SR").gameObject.SetActiveSafely(p1 == MusicalEvaluateType.MusicalEvaluateType_Perfect);
		m_titleStateGroup.transform.Find("R").gameObject.SetActiveSafely(p1 == MusicalEvaluateType.MusicalEvaluateType_Good || p1 == MusicalEvaluateType.MusicalEvaluateType_Miss);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
