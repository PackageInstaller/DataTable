using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class LoginUIController : UIControllerBase
{
	public static float m_fDebugReportTime = float.MinValue;

	public static float MAX_DEBUG_REPORT_TIME = 300f;

	public Action EventOnFinishShowUI;

	public Action EventOnToggleAgreement;

	private LoginUIServerInfo.ServerInfo m_currentSelectedServerId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_root;

	[AutoBind("./UserInteractionRoot", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_userInput;

	[AutoBind("./UserInteractionRoot/UserName/UserNameInputField", AutoBindAttribute.InitState.NotInit, false)]
	private InputField m_userNameInputField;

	[AutoBind("./UserInteractionRoot/Password/PasswordInputField", AutoBindAttribute.InitState.NotInit, false)]
	private InputField m_passwordtInputField;

	[AutoBind("./ServerGorup", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_serverListOpenButton;

	[AutoBind("./ServerGorup/ServerNameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_serverName;

	[AutoBind("./ClickStartPlayButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_loginButton;

	[AutoBind("./RightGroup/UserChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_switchUserButton;

	[AutoBind("./RightGroup/AnnouncementButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_announcementButton;

	[AutoBind("./RightGroup/LogButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_logButton;

	[AutoBind("./UnderDescGroup/VersionsText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_versionText;

	[AutoBind("./UnderDescGroup/UnderscoreLinkText", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_underscoreLinkText;

	[AutoBind("./RightGroup/ClearButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_clearButton;

	[AutoBind("./RightGroup/QRButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_qRButton;

	[AutoBind("./RightGroup/VideoButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_videoSettingBtn;

	[AutoBind("./AgreeToggle/SelectedButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_agreeToggleButton;

	[AutoBind("./AgreeToggle/AgreementButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_agreeOpenButton;

	[AutoBind("./AgreeToggle/PrivacyButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_privacyOpenButton;

	[AutoBind("./AgreeToggle/SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_agreeImage;

	[AutoBind("./ServerGorup/ServerState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_serverState;

	[AutoBind("./BorderImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_serverOpenObj;

	[AutoBind("./BorderImage/ServerOpenText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_serverOpenText;

	[AutoBind("./VideoDummy/Video", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_goVideo;

	[AutoBind("./RightGroup/AgeTip", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_ageTipsOpenButton;

	[AutoBind("./DescUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_descUIGo;

	[AutoBind("./DescUIPrefab/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_ageTipsCloseButton;

	private bool mbDescOpen;

	public event Action EventOnLoginButtonClick;

	public event Action EventOnServerListOpenButtonClick;

	public event Action EventOnSwitchUserButtonClick;

	public event Action EventOnAnnouncementOpenButtonClick;

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_root, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void TryPlayVideo()
	{
		if (m_goVideo == null)
		{
			return;
		}
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(LocalConfig.Instance.Data.LoginVideoId);
		if (configDataCutInVideo != null)
		{
			VideoCtrl component = m_goVideo.GetComponent<VideoCtrl>();
			if (component != null)
			{
				component.StartPlayVideo(configDataCutInVideo, null);
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_userNameInputField.text = PlayerPrefs.GetString("_UserName", m_userNameInputField.text);
		SetButtonClickListener("m_loginButton", LoginButtonClick);
		SetButtonClickListener("m_switchUserButton", SwitchUserButtonClick);
		SetButtonClickListener("m_serverListOpenButton", ServerListOpenButtonClick);
		SetButtonClickListener("m_announcementButton", AnnouncementOpenButtonClick);
		SetButtonClickListener("m_logButton", LogButtonClick);
		SetButtonClickListener("m_clearButton", ClearButtonClick);
		SetButtonClickListener("m_qRButton", QRButtonClick);
		SetButtonClickListener("m_agreeToggleButton", AgreeToggleButtonClick);
		SetButtonClickListener("m_agreeOpenButton", AgreeOpenButtonClick);
		SetButtonClickListener("m_privacyOpenButton", PrivacyOpenButtonClick);
		SetButtonClickListener("m_ageTipsOpenButton", AgeTipDescOpenButtonClick);
		SetButtonClickListener("m_ageTipsCloseButton", AgeTipDescCloseButtonClick);
		m_versionText.text = CommonUtility.GetVersionData();
		m_serverState.SetActiveSafely(p2: false);
		UpdateQrButton();
		if (m_goVideo != null)
		{
			GameObjectUtility.AddControllerToGameObject<VideoCtrl>(m_goVideo);
		}
		m_underscoreLinkText.OnClick.AddListener(OnClickLinkText);
	}

	public string GetUserName()
	{
		return m_userNameInputField.text;
	}

	public string GetPassword()
	{
		return m_passwordtInputField.text;
	}

	public void SetServerInfo(LoginUIServerInfo.ServerInfo p1, bool p2, string p3)
	{
		if (p1 == null)
		{
			CommonUtility.ShowErrorCodeStringInfo(-20);
			return;
		}
		m_currentSelectedServerId = p1;
		m_serverName.text = m_currentSelectedServerId.m_serverName;
		if (p1.GetState() == LoginUIServerInfo.ServerInfo.State.Hot)
		{
			m_serverState.SetActiveSafely(p2: true);
			m_serverState.SetToUIStateExtra("Hot");
		}
		else if (p1.GetState() == LoginUIServerInfo.ServerInfo.State.Crowded)
		{
			m_serverState.SetActiveSafely(p2: true);
			m_serverState.SetToUIStateExtra("Crowd");
		}
		else if (p1.GetState() == LoginUIServerInfo.ServerInfo.State.Normal)
		{
			m_serverState.SetActiveSafely(p2: true);
			m_serverState.SetToUIStateExtra("Fluency");
		}
		else if (p1.GetState() == LoginUIServerInfo.ServerInfo.State.Maintain)
		{
			m_serverState.SetActiveSafely(p2: true);
			m_serverState.SetToUIStateExtra("Safeguard");
		}
		else
		{
			m_serverState.SetActiveSafely(p2: false);
		}
		if (!p2)
		{
			m_serverOpenObj.SetActiveSafely(p2: true);
			m_serverOpenText.text = p3;
		}
		else
		{
			m_serverOpenObj.SetActiveSafely(p2: false);
		}
	}

	public void ShowAgreementToggle(bool p1)
	{
		m_agreeImage.gameObject.SetActiveSafely(p1);
	}

	public void UpdateQrButton()
	{
		if (Singleton<SDKProxy>.Instance.IsOfficalSDK() && (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer || Application.platform.ToString().Contains("OpenHarmony")))
		{
			m_qRButton.SetActiveSafely(p2: true);
		}
		else
		{
			m_qRButton.SetActiveSafely(p2: false);
		}
	}

	private void OnClickLinkText()
	{
		Application.OpenURL("https://beian.miit.gov.cn");
	}

	private void LoginButtonClick(UIControllerBase p1)
	{
		if (!string.IsNullOrEmpty(m_userNameInputField.text))
		{
			PlayerPrefs.SetString("_UserName", m_userNameInputField.text);
		}
		if (EventOnLoginButtonClick != null)
		{
			EventOnLoginButtonClick();
		}
	}

	public void SwitchUserButtonClick(UIControllerBase p1)
	{
		if (EventOnSwitchUserButtonClick != null)
		{
			EventOnSwitchUserButtonClick();
		}
	}

	private void ServerListOpenButtonClick(UIControllerBase p1)
	{
		if (EventOnServerListOpenButtonClick != null)
		{
			EventOnServerListOpenButtonClick();
		}
	}

	private void AnnouncementOpenButtonClick(UIControllerBase p1)
	{
		if (EventOnAnnouncementOpenButtonClick != null)
		{
			EventOnAnnouncementOpenButtonClick();
		}
	}

	public void OnFinishShow(bool p1)
	{
		if (EventOnFinishShowUI != null)
		{
			EventOnFinishShowUI();
		}
	}

	private void LogButtonClick(UIControllerBase p1)
	{
		PlayerSettingUITask.StartTask();
	}

	private void ClearButtonClick(UIControllerBase p1)
	{
		MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_MsgBox_LoginClearData), () =>
		{
			Debug.Log("[Login] ClearButtonClick DelAllLocal");
			BattleLocalManager.Instance.DelAllLocal();
			LocalConfigHelper.ClearLocalConfigData();
			GameManager.Instance.DeleteAllSessionTokenFile();
			ResourceManager.Instance.UnloadAllBundle("LoginUIController.ClearButtonClick");
			ResourceManager.Instance.UnloadUnusedResourceAll();
			AssetBundle.UnloadAllAssetBundles(unloadAllObjects: false);
			bool flag = Caching.ClearCache();
			ResourceManager.Instance.ClearForCacheLost();
			LoaderUtil.ClearHybridData();
			Debug.Log("[ResourceManager] Clear Cache... " + flag);
			Singleton<SDKProxy>.Instance.Exit();
			Application.Quit();
		}, null);
	}

	private void QRButtonClick(UIControllerBase p1)
	{
		Singleton<SDKProxy>.Instance.StartQRLogin();
	}

	private void AgreeToggleButtonClick(UIControllerBase p1)
	{
		if (EventOnToggleAgreement != null)
		{
			EventOnToggleAgreement();
		}
	}

	private void AgreeOpenButtonClick(UIControllerBase p1)
	{
		Singleton<SDKProxy>.Instance.AgreementShow();
	}

	private void PrivacyOpenButtonClick(UIControllerBase p1)
	{
		Singleton<SDKProxy>.Instance.PrivacyShow();
	}

	private void AgeTipDescOpenButtonClick(UIControllerBase p1)
	{
		mbDescOpen = true;
		m_descUIGo.SetActiveSafely(p2: true);
		if (m_descUIGo != null)
		{
			m_descUIGo.SetToUIStateExtra("Show");
		}
	}

	private void AgeTipDescCloseButtonClick(UIControllerBase p1)
	{
		mbDescOpen = false;
		if (m_descUIGo != null)
		{
			m_descUIGo.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
			{
				m_descUIGo.SetActiveSafely(p2: false);
			});
		}
	}
}
