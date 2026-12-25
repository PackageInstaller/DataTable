using SystemClipboard;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class PlayerInfoUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerNameText;

	[AutoBind("./Detail/NameTagDunmmy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDunmmy;

	[AutoBind("./Detail/TeamExpGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerLvNum;

	[AutoBind("./Detail/AccountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerIdText;

	[AutoBind("./Detail/TeamExpGroup/ExpValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerNextLvNum;

	[AutoBind("./Detail/TeamExpGroup/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_playerExpImage;

	[AutoBind("./Detail/ChangeNameButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_changeNameButton;

	[AutoBind("./Detail/CopyButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_copyButton;

	[AutoBind("./Detail/BottomGroup/SetButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_setButton;

	[AutoBind("./Detail/BottomGroup/SignInButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_signButton;

	[AutoBind("./Detail/BottomGroup/AccountChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_accountChangeButton;

	[AutoBind("./Detail/BottomGroup/CenterButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_centerButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bgButton;

	[AutoBind("./Detail/CharBgImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charBgImage;

	[AutoBind("./Detail/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headIcon;

	[AutoBind("./Detail/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_headButton;

	[AutoBind("./Detail/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_headDummy;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_colseButton;

	[AutoBind("./Detail/TeamExpGroup/NextLevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nextExpText;

	[AutoBind("./Detail/CardButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_cardButton;

	[AutoBind("./Detail/VersionInformationText/VersionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_versionTxt;

	[AutoBind("./Detail/ButtonGroup/Button1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_pushSettingBtn;

	[AutoBind("./Detail/ButtonGroup/Button2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_exchangeButton;

	[AutoBind("./Detail/ButtonGroup/Button3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_operationalNoticeBtn;

	[AutoBind("./Detail/ButtonGroup/Button4", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_goButton;

	[AutoBind("./Detail/ButtonGroup/Button5", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_videoButton;

	[AutoBind("./Detail/ButtonGroup/Button6", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_liveButton;

	public UIProcess CreateShowUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdatePlayerInfo()
	{
		m_operationalNoticeBtn.SetActiveSafely(OperationalNoticeUtil.HaveNotice());
		m_pushSettingBtn.SetActiveSafely(PlayerPushSettingUITask.IsShowPushBtn());
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			m_playerNameText.text = projectUPlayerContext.GamePlayer._0024vjD();
			UIUtility.SetPlayerNameplate(m_nameTagDunmmy, projectUPlayerContext.GamePlayer._0024izD().EquipTitleId);
			string text = projectUPlayerContext.GamePlayer._0024wjD().ToString();
			m_playerLvNum.text = text;
			int num = projectUPlayerContext.GamePlayer._0024xjD();
			int num2 = ((projectUPlayerContext.GamePlayer._0024XjD() > 0) ? projectUPlayerContext.GamePlayer._0024XjD() : 0);
			float fillAmount = (float)num / (float)num2;
			m_playerExpImage.fillAmount = fillAmount;
			m_playerNextLvNum.text = (num2 - num).ToString();
			m_playerIdText.text = projectUPlayerContext.GamePlayer._0024qkD();
			m_nextExpText.text = (num2 - num).ToString();
			int headPortrait = HeadIconTools.GetHeadPortrait(projectUPlayerContext.GamePlayer._0024yjD());
			UIUtility.SetSmallHeadIcon(m_headIcon, m_charBgImage, headPortrait);
			UIUtility.SetSelfPlayerHeadFrame(m_headDummy.transform, projectUPlayerContext.GamePlayer._0024zjD());
			if (m_videoButton.gameObject.activeSelf)
			{
				m_videoButton.GetComponent<CommonUIStateController>().SetToUIStateExtra(LocalConfig.Instance.Data.ScreenRecordOn ? "Open" : "Close");
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_copyButton.onClick.AddListener(OnCopyButtonClick);
		if (Singleton<SDKProxy>.Instance.IsOfficalSDK())
		{
			m_centerButton.gameObject.SetActiveSafely(p2: true);
		}
		else
		{
			m_centerButton.gameObject.SetActiveSafely(p2: false);
		}
		m_versionTxt.text = CommonUtility.GetVersionData();
		m_liveButton.SetActiveSafely(p2: false);
		m_videoButton.SetActiveSafely(p2: false);
		m_exchangeButton.SetActiveSafely(!Singleton<SDKProxy>.Instance.iOSReview);
	}

	private void OnCopyButtonClick()
	{
		Clipboard.Text = m_playerIdText.text;
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CopyUserIdTip);
	}
}
