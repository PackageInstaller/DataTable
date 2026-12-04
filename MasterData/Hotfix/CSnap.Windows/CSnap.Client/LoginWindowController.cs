#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Setting;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class LoginWindowController : AWindowController
{
	private MonoLoginWindowController monoData;

	private Server_Info curServerInfo;

	private ModelLogin _modelLogin;

	private Animation _blurAnim;

	private bool _sdkSignin;

	private bool _isGuestSignin;

	private bool _isTcpConnectAndGuestSignin;

	private uint _timer;

	private const string ANIM_BLUR_FADEIN = "Ani_CommonWindow_In";

	private const string ANIM_BLUR_FADEOUT = "Ani_CommonWindow_Out";

	private const string KEY_AGREE_SERVICE = "key_agree_service";

	private const string KEY_AGREE_POLICY = "key_agree_policy";

	private bool _ShowBtnMenu;

	private bool ShowBtnMenu
	{
		set
		{
			_ShowBtnMenu = value;
			RefreshBtnMenu();
		}
	}

	protected override void OnInit()
	{
		_blurAnim = monoData.transMask.GetComponent<Animation>();
	}

	protected override void OnOpen()
	{
		MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_EnterLoginWindow();
		_modelLogin = ModelFacade4All.GetModel<ModelLogin>();
		Signals.Get<LoginWindowGetServerListDatasSignal>().AddListener(OnGetServerListDatas);
		Signals.Get<RefreshAnnouncementRedDotSignal>().AddListener(RefreshAnnoRedDot);
		Signals.Get<GetIpApiSignal>().AddListener(OnGetIpApiSignal);
		UIUtils.SetActive(monoData.imgReddot.gameObject, flag: false);
		UIUtils.SetActive(monoData.goContent.gameObject, flag: false);
		UIUtils.SetActive(monoData.transMask.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnCustomerService.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnUserZone.gameObject, flag: false);
		monoData.txtVerson.SetText(HotfixStart.GetResVersion());
		if (Debug.isDebugBuild)
		{
			Debug.Log("HotfixStart ---- run");
			monoData.txtVerson.SetText("HotfixRes:" + HotfixStart.GetResVersion());
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(monoData.grpCheck1.GetComponent<RectTransform>());
		LayoutRebuilder.ForceRebuildLayoutImmediate(monoData.grpCheck2.GetComponent<RectTransform>());
		monoData.toggleService.isOn = PlayerPrefs.GetInt("key_agree_service", 0) == 1;
		monoData.togglePolicy.isOn = PlayerPrefs.GetInt("key_agree_policy", 0) == 1;
		monoData.toggleService.onValueChanged.AddListener(OnToggleService);
		monoData.togglePolicy.onValueChanged.AddListener(OnTogglePolicy);
		_isTcpConnectAndGuestSignin = false;
		_isGuestSignin = ModelFacade4All.GetModel<ModelPlayer>().IsGuest;
		_sdkSignin = false;
		UIUtils.SetActive(monoData.btnTest.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnEnter.gameObject, flag: true);
		UIUtils.SetActive(monoData.btnCustomerService.gameObject, flag: true);
		UIUtils.SetActive(monoData.btnUserZone.gameObject, flag: true);
		UIUtils.SetActive(monoData.imgCSReddot.gameObject, flag: false);
		Signals.Get<SDKSignEventSignal>().AddListener(OnSDKEvent);
		_modelLogin.StartUpSDK();
		monoData.uiVideoItem.PlayVideo(isLoop: true);
		ShowBtnMenu = false;
	}

	protected override void OnClose()
	{
		ClearTimer();
		Signals.Get<LoginWindowGetServerListDatasSignal>().RemoveListener(OnGetServerListDatas);
		Signals.Get<RefreshAnnouncementRedDotSignal>().RemoveListener(RefreshAnnoRedDot);
		Signals.Get<GetIpApiSignal>().RemoveListener(OnGetIpApiSignal);
		Signals.Get<SDKSignEventSignal>().RemoveListener(OnSDKEvent);
		monoData.toggleService.onValueChanged.RemoveListener(OnToggleService);
		monoData.togglePolicy.onValueChanged.RemoveListener(OnTogglePolicy);
	}

	private void OnGetIpApiSignal()
	{
		_modelLogin.InitSDK();
		if (_isGuestSignin)
		{
			MonoSingleton<ChannelSDKManager>.Instance.IsGuest = true;
			GetHttpServers();
			UIUtils.SetActive(monoData.btnEnter.gameObject, flag: false);
		}
	}

	private void OnRepaire()
	{
		MonoSingleton<UIViewManager>.Instance.ShowMessageBox(LocalizationManager.Instance.GetLanguage(165601uL), LocalizationManager.Instance.GetLanguage(711uL), 0, () =>
		{
			try
			{
				PlayerPrefs.DeleteAll();
				VFileSystem.Instance.ClearOuterPackage();
				PlatformAPI.Restart();
			}
			catch (Exception)
			{
			}
		}, null, null, null, null);
	}

	private void GetHttpServers()
	{
		UIDropDown dropdownHttpServer = monoData.dropdownHttpServer;
		dropdownHttpServer.ClearOptions();
		List<string> list = new List<string>();
		if (_modelLogin.HttpServers.Count == 0)
		{
			CSnapLogInstance.Error("服务器列表为空，请检查modelLogin中HttpServers对应SDK服务器地址是否初始化正确！");
			return;
		}
		if (_modelLogin.HttpServers.Count == 1)
		{
			UIUtils.SetActive(dropdownHttpServer.gameObject, flag: false);
			ChangeHttpLoginUrl(0);
			return;
		}
		UIUtils.SetActive(dropdownHttpServer.gameObject, flag: true);
		foreach (GameSetting.HttpServer httpServer in _modelLogin.HttpServers)
		{
			list.Add(httpServer.name);
		}
		dropdownHttpServer.AddOptions(list);
		dropdownHttpServer.value = _modelLogin.LocalHttpIndex;
		dropdownHttpServer.onValueChanged.RemoveAllListeners();
		dropdownHttpServer.onValueChanged.AddListener(OnChangeServerList);
		ChangeHttpLoginUrl(_modelLogin.LocalHttpIndex);
	}

	private void OnChangeServerList(int index)
	{
		_modelLogin.LocalZoneId = 0;
		ChangeHttpLoginUrl(index);
	}

	private void ChangeHttpLoginUrl(int index)
	{
		_modelLogin.GetHttpLoginUrl(index);
	}

	private void OnGetServerListDatas()
	{
		curServerInfo = _modelLogin.GetServerDataById((uint)_modelLogin.localServerId).server_info;
		monoData.txtServerName.SetText(curServerInfo.name);
		monoData.txtServer.SetText($"{curServerInfo.server_id}sv");
		if (!string.IsNullOrEmpty(_modelLogin.localUserId))
		{
			monoData.inputUserId.SetText(_modelLogin.localUserId);
		}
		if (_isTcpConnectAndGuestSignin || _sdkSignin)
		{
			TcpConnect(OnConnectTcpAndLogin);
		}
		else
		{
			TcpConnect(OnConnectTcp);
		}
	}

	private void TcpConnect(Action<bool> callback = null)
	{
		MonoSingleton<UIViewManager>.Instance.ShowScreenMask(WaitPanelType.Immediate);
		string[] array = curServerInfo.login_addr.Split(":");
		int result = 80;
		if (array.Length >= 2)
		{
			int.TryParse(array[1], out result);
		}
		_modelLogin.TcpContent(array[0], result, callback);
	}

	private void OnConnectTcp(bool isSuccess)
	{
		MonoSingleton<UIViewManager>.Instance.HideScreenMask();
		UIUtils.SetActive(monoData.btnEnter.gameObject, flag: true);
	}

	private void OnConnectTcpAndLogin(bool isSuccess)
	{
		MonoSingleton<UIViewManager>.Instance.HideScreenMask();
		if (isSuccess)
		{
			DoLogin(_isTcpConnectAndGuestSignin);
			_isTcpConnectAndGuestSignin = false;
		}
	}

	private void DoLogin(bool guestLogin = false)
	{
		ModelFacade4All.GetModel<ModelCommand>().SetDisconnect(isDisconnected: false);
		MonoSingleton<ChannelSDKManager>.Instance.GetUserData(out var _, out var UserId, out var _);
		_modelLogin.DoLogin(UserId, curServerInfo.server_id, guestLogin);
	}

	private void AgreeService()
	{
	}

	private void RefreshBtnMenu()
	{
		UIUtils.SetActive(monoData.imgIconOpen.gameObject, !_ShowBtnMenu);
		UIUtils.SetActive(monoData.imgIconClose.gameObject, _ShowBtnMenu);
		UIUtils.SetActive(monoData.grpBtnMenu.gameObject, _ShowBtnMenu);
	}

	private void ShowTransBlur()
	{
		ClearTimer();
		UIUtils.SetActive(monoData.transMask.gameObject, flag: true);
		monoData.uiblur.OnOpen();
		_blurAnim.Play("Ani_CommonWindow_In");
		MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_LoginPage();
	}

	private void HideTransBlur()
	{
		float length = _blurAnim.get_Item("Ani_CommonWindow_Out").length;
		_timer = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimeEnd, length);
		_blurAnim.Play("Ani_CommonWindow_Out");
	}

	private void ClearTimer()
	{
		if (_timer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timer);
			_timer = 0u;
		}
	}

	private void OnTimeEnd()
	{
		ClearTimer();
		UIUtils.SetActive(monoData.transMask.gameObject, flag: false);
		monoData.uiblur.OnClose();
	}

	private void OnClickAnnouncementBtn()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("AnnouncementPanelController");
	}

	private void OnClickLogoutBtn()
	{
		PlatformAPI.QuitApp();
	}

	private void OnClickAccountBtn()
	{
		_ = _sdkSignin;
		MonoSingleton<ChannelSDKManager>.Instance.AccountSwitch();
	}

	private void OnClickBtnSelectServer()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SelectServerPanelController", "LoginWindowController");
	}

	private void OnClickEnterBtn()
	{
		if (!_sdkSignin)
		{
			if (!_isGuestSignin)
			{
				OnClickSDKBtn();
			}
			else if (!_modelLogin.GetServerSuccess)
			{
				_modelLogin.ReGetHttpLoginUrl();
			}
			else if (!_modelLogin.TcpConnected)
			{
				TcpConnect(OnConnectTcpAndLogin);
			}
			else if (_isGuestSignin)
			{
				DoLogin(guestLogin: true);
			}
			else
			{
				DoLogin();
			}
		}
		else if (!_modelLogin.GetServerSuccess)
		{
			_modelLogin.ReGetHttpLoginUrl();
		}
		else if (!_modelLogin.TcpConnected)
		{
			TcpConnect(OnConnectTcpAndLogin);
		}
		else
		{
			DoLogin();
		}
	}

	private void OnClickGuestBtn()
	{
		MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_LoginAttempt();
		HideTransBlur();
		if (_modelLogin.TcpDisconnected)
		{
			_isTcpConnectAndGuestSignin = true;
			MonoSingleton<ChannelSDKManager>.Instance.IsGuest = true;
			GetHttpServers();
		}
		else
		{
			DoLogin(guestLogin: true);
		}
	}

	private void OnClickSDKBtn()
	{
		MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_LoginAttempt();
		MonoSingleton<ChannelSDKManager>.Instance.ChannelSignIn();
	}

	private void OnClickPolicyBtn()
	{
		GameSetting.HttpServer curHttpServer = _modelLogin.CurHttpServer;
		if (curHttpServer != null)
		{
			PlatformAPI.OpenWeb(curHttpServer.policyUrl);
		}
	}

	private void OnClickServiceBtn()
	{
		GameSetting.HttpServer curHttpServer = _modelLogin.CurHttpServer;
		if (curHttpServer != null)
		{
			PlatformAPI.OpenWeb(curHttpServer.serviceUrl);
		}
	}

	private void OnClickCloseMaskBtn()
	{
		HideTransBlur();
	}

	private void OnClickTestBtn()
	{
		UIUtils.SetActive(monoData.goContent.gameObject, flag: true);
		UIDropDown dropdownHttpServer = monoData.dropdownHttpServer;
		dropdownHttpServer.ClearOptions();
		List<string> list = new List<string>();
		if (_modelLogin.HttpServers.Count == 0)
		{
			CSnapLogInstance.Error("服务器列表为空，请检查modelLogin中HttpServers对应SDK服务器地址是否初始化正确！");
			return;
		}
		foreach (GameSetting.HttpServer httpServer in _modelLogin.HttpServers)
		{
			list.Add(httpServer.name);
		}
		dropdownHttpServer.AddOptions(list);
		dropdownHttpServer.value = _modelLogin.LocalHttpIndex;
		dropdownHttpServer.onValueChanged.RemoveAllListeners();
		dropdownHttpServer.onValueChanged.AddListener(OnChangeServerListTest);
	}

	private void OnChangeServerListTest(int index)
	{
		_modelLogin.LocalZoneId = 0;
		_modelLogin.LocalHttpIndex = index;
	}

	private void OnClickShowBtn()
	{
		ShowBtnMenu = !_ShowBtnMenu;
	}

	private void OnTogglePolicy(bool isOn)
	{
		int value = (isOn ? 1 : 0);
		PlayerPrefs.SetInt("key_agree_policy", value);
	}

	private void OnToggleService(bool isOn)
	{
		int value = (isOn ? 1 : 0);
		PlayerPrefs.SetInt("key_agree_service", value);
	}

	private void OnOpenCustomerService()
	{
		MonoSingleton<ChannelSDKManager>.Instance.OpenCustomerService();
	}

	private void OnOpenUserZone()
	{
		MonoSingleton<ChannelSDKManager>.Instance.OpenUserZone();
	}

	private void RefreshAnnoRedDot()
	{
		int curRedDotNum = ModelFacade4Lobby.GetModel<ModelAnnouncement>().CurRedDotNum;
		UIUtils.SetActive(monoData.imgReddot.gameObject, curRedDotNum > 0);
	}

	private void OnSDKEvent(E_SDK_EVENT state, bool success)
	{
		switch (state)
		{
		case E_SDK_EVENT.SignIn:
			OnSDKSignIn(success);
			break;
		case E_SDK_EVENT.SignOut:
			OnSDKSignOut();
			break;
		}
	}

	private void OnSDKSignIn(bool success)
	{
		_sdkSignin = success;
		if (success)
		{
			_isGuestSignin = false;
			MonoSingleton<ChannelSDKManager>.Instance.GetUserData(out var IdToken, out var UserId, out var _);
			if (!string.IsNullOrEmpty(IdToken) && !string.IsNullOrEmpty(UserId))
			{
				monoData.inputUserId.SetText(UserId);
				MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_LoginSuccess();
				GetHttpServers();
			}
		}
	}

	private void OnSDKSignOut()
	{
		_sdkSignin = false;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoLoginWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnAnnouncement.onClick.AddListener(OnClickAnnouncementBtn);
		monoData.btnLogOut.onClick.AddListener(OnClickLogoutBtn);
		monoData.btnAccount.onClick.AddListener(OnClickAccountBtn);
		monoData.btnEnter.onClick.AddListener(OnClickEnterBtn);
		monoData.btnGuest.onClick.AddListener(OnClickGuestBtn);
		monoData.btnSDK.onClick.AddListener(OnClickSDKBtn);
		monoData.btnSelectServer.onClick.AddListener(OnClickBtnSelectServer);
		monoData.btnPolicy.onClick.AddListener(OnClickPolicyBtn);
		monoData.btnService.onClick.AddListener(OnClickServiceBtn);
		monoData.btnCloseMask.onClick.AddListener(OnClickCloseMaskBtn);
		monoData.btnTest.onClick.AddListener(OnClickTestBtn);
		monoData.btnCustomerService.onClick.AddListener(OnOpenCustomerService);
		monoData.btnUserZone.onClick.AddListener(OnOpenUserZone);
		monoData.btnDeleteCache.onClick.AddListener(OnRepaire);
		monoData.btnShow.onClick.AddListener(OnClickShowBtn);
	}

	protected override void RemoveListeners()
	{
		monoData.btnAnnouncement.onClick.RemoveListener(OnClickAnnouncementBtn);
		monoData.btnLogOut.onClick.RemoveListener(OnClickLogoutBtn);
		monoData.btnAccount.onClick.RemoveListener(OnClickAccountBtn);
		monoData.btnEnter.onClick.RemoveListener(OnClickEnterBtn);
		monoData.btnGuest.onClick.RemoveListener(OnClickGuestBtn);
		monoData.btnSDK.onClick.RemoveListener(OnClickSDKBtn);
		monoData.btnSelectServer.onClick.RemoveListener(OnClickBtnSelectServer);
		monoData.btnPolicy.onClick.RemoveListener(OnClickPolicyBtn);
		monoData.btnService.onClick.RemoveListener(OnClickServiceBtn);
		monoData.btnCloseMask.onClick.RemoveListener(OnClickCloseMaskBtn);
		monoData.btnTest.onClick.RemoveListener(OnClickTestBtn);
		monoData.btnCustomerService.onClick.RemoveListener(OnOpenCustomerService);
		monoData.btnUserZone.onClick.RemoveListener(OnOpenUserZone);
		monoData.btnDeleteCache.onClick.RemoveListener(OnRepaire);
		monoData.btnShow.onClick.RemoveListener(OnClickShowBtn);
	}
}
