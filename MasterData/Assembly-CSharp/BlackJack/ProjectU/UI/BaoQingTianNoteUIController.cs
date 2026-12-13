using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianNoteUIController : UIControllerBase
{
	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./RightButtonGroup/BossButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_gotoClueButton;

	[AutoBind("./RightButtonGroup/NoteButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_casePanelButton;

	[AutoBind("./RightButtonGroup/NoteButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_casePanelButtonStateCtrl;

	[AutoBind("./RightButtonGroup/NoteButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_casePanelButtonRedPoint;

	[AutoBind("./RightButtonGroup/PeopleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_personagePanelButton;

	[AutoBind("./RightButtonGroup/PeopleButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_personagePanelButtonStateCtrl;

	[AutoBind("./RightButtonGroup/PeopleButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_personagePanelButtonRedPoint;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Book", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bookStateCtrl;

	protected override void OnBindFiledsCompleted()
	{
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public UIProcess GetModeChangeUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_bookStateCtrl, _1 ? "2TO1" : "1TO2", false, true));
	}

	public void UpdatePanel(bool _1)
	{
		m_casePanelButtonStateCtrl.SetToUIStateExtra((!_1) ? "Normal" : "Gray");
		m_personagePanelButtonStateCtrl.SetToUIStateExtra(_1 ? "Normal" : "Gray");
		m_casePanelButtonRedPoint.SetActiveSafely(BaoQTUtilty.HasCaseDescRedPoint());
		m_personagePanelButtonRedPoint.SetActiveSafely(BaoQTUtilty.HasCharacterRedPoint());
	}

	public void SetBookState(bool _1)
	{
		m_bookStateCtrl.SetToUIStateExtra(_1 ? "Detail1Stay" : "Detail2Stay");
	}
}
