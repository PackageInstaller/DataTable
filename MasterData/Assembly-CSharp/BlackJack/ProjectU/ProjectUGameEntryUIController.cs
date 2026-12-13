using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Loc;
using BlackJack.ProjectU.Utility;
using GameProject.Script.Runtime.Static.GameEntry;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU;

public class ProjectUGameEntryUIController : UIControllerBase
{
	public ProjectUGameEntryMsgBoxUICtrl MsgBoxCtrl;

	private string[] mDotArray = new string[3] { ".", "..", "..." };

	private DateTime mLoadOutTime;

	private int miDotCount;

	private string msMsg;

	[AutoBind("./DownLoadTitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_downloadText;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./SecondPart/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_healthGameNotice1;

	[AutoBind("./SecondPart/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_healthGameNotice2;

	[AutoBind("./FirstPart/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_copyRightNotice;

	[AutoBind("./MessageBoxUIPrefab/Detail/TitleGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_reminder_part1;

	[AutoBind("./MessageBoxUIPrefab/Detail/TitleGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_reminder_part2;

	[AutoBind("./MessageBoxUIPrefab/Detail/Toggle/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dontShowThisLogin;

	[AutoBind("./MessageBoxUIPrefab/Detail/ButtonGroup/ConfirmButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_confirm;

	[AutoBind("./MessageBoxUIPrefab/Detail/ButtonGroup/CancelButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cancel;

	[AutoBind("EntryUIPrefab/Msg", AutoBindAttribute.InitState.NotInit, false)]
	public Text Msg;

	[AutoBind("EntryUIPrefab/ProcessBar/ProgressValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text ProcessBarTxt;

	[AutoBind("EntryUIPrefab/ProcessBar", AutoBindAttribute.InitState.NotInit, false)]
	public Slider ProcessBar;

	[AutoBind("EntryUIPrefab/MessageBoxUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject MsgBox;

	[AutoBind("./BGImgaes/BannerImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bannerImage1;

	[AutoBind("./BGImgaes/BannerImage2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bannerImage2;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		ProcessBar.value = 0f;
		Msg.text = "";
		ProcessBarTxt.text = "";
		mLoadOutTime = DateTime.Now.AddSeconds(0.5);
		MsgBoxCtrl = GameObjectUtility.AddControllerToGameObject<ProjectUGameEntryMsgBoxUICtrl>(MsgBox);
	}

	public void SetEntryLoc(ProjectUGameEntryLoc _1)
	{
		m_downloadText.text = _1[ProjectUGameEntryLoc_EText.DownloadingUpdates];
		m_healthGameNotice1.text = _1[ProjectUGameEntryLoc_EText.HealthGameNotice1];
		m_healthGameNotice2.text = _1[ProjectUGameEntryLoc_EText.HealthGameNotice2];
		m_reminder_part1.text = _1[ProjectUGameEntryLoc_EText.ReminderPart1];
		m_reminder_part2.text = _1[ProjectUGameEntryLoc_EText.ReminderPart2];
		m_dontShowThisLogin.text = _1[ProjectUGameEntryLoc_EText.DontShowThisLogin];
		m_confirm.text = _1[ProjectUGameEntryLoc_EText.Confirm];
		m_cancel.text = _1[ProjectUGameEntryLoc_EText.Cancel];
	}

	public UIProcess CreateShowUIProcess()
	{
		if (m_commonUIState != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Show", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: true);
			action(obj: true);
		});
	}

	public void SetMsg(string _1)
	{
		msMsg = _1;
		Msg.text = _1;
		ProcessBarTxt.gameObject.SetActiveSafely(_1: false);
	}

	public void SetProcessBar(bool _1, float _1)
	{
		ProcessBar.gameObject.SetActive(_1);
		ProcessBar.value = _1;
	}

	public void SetProcessBarTxt(string _1)
	{
		ProcessBarTxt.gameObject.SetActiveSafely(_1: true);
		ProcessBarTxt.text = _1;
	}

	public void Update()
	{
		if (mLoadOutTime < DateTime.Now)
		{
			mLoadOutTime = DateTime.Now.AddSeconds(0.5);
			miDotCount++;
			if (!string.IsNullOrEmpty(Msg.text))
			{
				Msg.text = msMsg + mDotArray[miDotCount % 3];
			}
		}
	}
}
