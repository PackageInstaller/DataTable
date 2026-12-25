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

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public UIProcess GetModeChangeUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_bookStateCtrl, p1 ? "2TO1" : "1TO2", p3: false, p4: true));
	}

	public void UpdatePanel(bool p1)
	{
		m_casePanelButtonStateCtrl.SetToUIStateExtra((!p1) ? "Normal" : "Gray");
		m_personagePanelButtonStateCtrl.SetToUIStateExtra(p1 ? "Normal" : "Gray");
		m_casePanelButtonRedPoint.SetActiveSafely(BaoQTUtilty.HasCaseDescRedPoint());
		m_personagePanelButtonRedPoint.SetActiveSafely(BaoQTUtilty.HasCharacterRedPoint());
	}

	public void SetBookState(bool p1)
	{
		m_bookStateCtrl.SetToUIStateExtra(p1 ? "Detail1Stay" : "Detail2Stay");
	}
}
