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

	public void SetEntryLoc(ProjectUGameEntryLoc p1)
	{
		m_downloadText.text = p1[ProjectUGameEntryLoc_EText.DownloadingUpdates];
		m_healthGameNotice1.text = p1[ProjectUGameEntryLoc_EText.HealthGameNotice1];
		m_healthGameNotice2.text = p1[ProjectUGameEntryLoc_EText.HealthGameNotice2];
		m_reminder_part1.text = p1[ProjectUGameEntryLoc_EText.ReminderPart1];
		m_reminder_part2.text = p1[ProjectUGameEntryLoc_EText.ReminderPart2];
		m_dontShowThisLogin.text = p1[ProjectUGameEntryLoc_EText.DontShowThisLogin];
		m_confirm.text = p1[ProjectUGameEntryLoc_EText.Confirm];
		m_cancel.text = p1[ProjectUGameEntryLoc_EText.Cancel];
	}

	public UIProcess CreateShowUIProcess()
	{
		if (m_commonUIState != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Show", p3: false, p4: true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> p1) =>
		{
			gameObject.SetActive(value: true);
			p1(obj: true);
		});
	}

	public void SetMsg(string p1)
	{
		msMsg = p1;
		Msg.text = p1;
		ProcessBarTxt.gameObject.SetActiveSafely(p2: false);
	}

	public void SetProcessBar(bool p1, float p2)
	{
		ProcessBar.gameObject.SetActive(p1);
		ProcessBar.value = p2;
	}

	public void SetProcessBarTxt(string p1)
	{
		ProcessBarTxt.gameObject.SetActiveSafely(p2: true);
		ProcessBarTxt.text = p1;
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
