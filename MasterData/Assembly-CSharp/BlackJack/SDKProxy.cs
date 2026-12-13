using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ConfigData;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.Networking;

namespace BlackJack;

public class SDKProxy : Singleton<SDKProxy>
{
	public enum E_STATE
	{
		E_UN_INIT,
		E_INIT,
		E_LOGIN,
		E_LOGIN_AGENT
	}

	public E_STATE meState;

	private HttpRequest mLoginAgentRequest;

	private HttpRequest mUploadBattleLog;

	private static bool mbSwitchUser;

	private string msAgreement = "http://www.zlongame.com/html/login/agreement.html";

	private string msPrivacy = "http://www.zlongame.com/html/login/privacy.html";

	private const string msUploadBattleLogUrl = "http://game-sdkbi.zlongame.com:9081/pd-bi-log-service/UploadHttpServlet";

	public const string BattleLogAppKey = "1571725187985";

	private double mdPrice;

	public string PlatformName { get; set; }

	public string UserId { get; set; }

	public string Token { get; set; }

	public bool iOSReview => false;

	public bool IsInit => meState >= E_STATE.E_INIT;

	public bool IsLoginAgent => meState >= E_STATE.E_LOGIN_AGENT;

	public bool IsExitSuccess
	{
		get
		{
			if (IsInit)
			{
				return PDSDK.Instance.IsExitSuccess;
			}
			return false;
		}
	}

	public new void Init()
	{
		PDSDK.Instance.m_eventInitCallback = PDSDK_OnInitCB;
		if (!PDSDK.Instance.isInit)
		{
			PDSDK.Instance.Init();
		}
		else
		{
			PDSDK_OnInitCB(_1: true);
		}
	}

	public void Login()
	{
		Debug.Log("[SDKProxy]SDK Login !");
		if (meState == E_STATE.E_INIT)
		{
			Debug.Log("[SDKProxy]PDSDK Login !");
			PDSDK.Instance.Login("TianDiJie");
		}
	}

	public void Logout()
	{
		if (meState == E_STATE.E_LOGIN || meState == E_STATE.E_LOGIN_AGENT)
		{
			PDSDK.Instance.Logout("TianDiJie");
		}
	}

	private static bool GetSwitchUser()
	{
		return mbSwitchUser;
	}

	private static void SetSwitchUser(bool _1)
	{
		mbSwitchUser = _1;
	}

	public IEnumerator SwitchUser()
	{
		if (meState == E_STATE.E_LOGIN || meState == E_STATE.E_LOGIN_AGENT)
		{
			SetSwitchUser(_1: true);
			Logout();
		}
		while (meState != E_STATE.E_INIT)
		{
			yield return new WaitForSeconds(0.1f);
		}
		yield return new WaitForSeconds(0.3f);
		Login();
		SetSwitchUser(_1: false);
	}

	public void LoginAgent(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			Debug.LogError("[SDKProxy]Login Agent Url is NULL!!");
			return;
		}
		if (PDSDK.Instance.m_LoginResult.Count < 3)
		{
			Debug.LogError("[SDKProxy]Login Agent m_LoginResult is error!!");
			return;
		}
		string text = string.Format("{0}?{1}={2}&{3}={4}&{5}={6}&{7}={8}", _1, "opcode", WWW.EscapeURL(PDSDK.Instance.m_LoginResult.get_Item(1)), "channelId", WWW.EscapeURL(PDSDK.Instance.m_LoginResult.get_Item(2)), "data", WWW.EscapeURL(PDSDK.Instance.m_LoginResult.get_Item(0)), "deviceId", WWW.EscapeURL(PDSDK.Instance.GetDeviceID()));
		Debug.Log($"[SDKProxy] LoginAgent start {text}");
		mLoginAgentRequest = MonoSingleton<HttpManager>.Instance._0024Mob(text, 10);
		MonoSingleton<HttpManager>.Instance._0024Nob(mLoginAgentRequest, OnLoginAgentSuccess, OnLoginAgentFail);
	}

	public void LoginAgentWithCB(string _1, Action _1, Action _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			Debug.LogError("[SDKProxy]Login Agent Url is NULL!!");
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		if (PDSDK.Instance.m_LoginResult.Count < 3)
		{
			Debug.LogError("[SDKProxy]Login Agent m_LoginResult is error!!");
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		string text = string.Format("{0}?{1}={2}&{3}={4}&{5}={6}&{7}={8}", _1, "opcode", WWW.EscapeURL(PDSDK.Instance.m_LoginResult.get_Item(1)), "channelId", WWW.EscapeURL(PDSDK.Instance.m_LoginResult.get_Item(2)), "data", WWW.EscapeURL(PDSDK.Instance.m_LoginResult.get_Item(0)), "deviceId", WWW.EscapeURL(PDSDK.Instance.GetDeviceID()));
		Debug.Log($"[SDKProxy] LoginAgent start {text}");
		mLoginAgentRequest = MonoSingleton<HttpManager>.Instance._0024Mob(text, 10);
		MonoSingleton<HttpManager>.Instance._0024Nob(mLoginAgentRequest, (UnityWebRequest unityWebRequest) =>
		{
			try
			{
				JsonData jsonData = JsonMapper.ToObject(unityWebRequest.downloadHandler.text);
				string text2 = jsonData["status"].ToString();
				Debug.Log("[SDKProxy] OnLoginAgentSuccess: " + unityWebRequest.downloadHandler.text);
				if (text2 == "ok")
				{
					PlatformName = jsonData["platformName"].ToString();
					UserId = jsonData["userId"].ToString();
					Token = jsonData["token"].ToString();
					meState = E_STATE.E_LOGIN_AGENT;
					Debug.Log("[SDKProxy]SDK LoginAgent Success!");
					if (_1 != null)
					{
						_1();
					}
					Event(4);
					Event(7);
				}
				else
				{
					string text3 = jsonData["error"].ToString();
					HandleSDKError(text3);
					if (_1 != null)
					{
						_1();
					}
					Singleton<EventManager>.Instance._0024sNb(EventID.LOGINAGENT_FAIL, text3);
				}
			}
			catch (Exception ex)
			{
				HandleSDKError(ex.Message, _1: true);
				if (_1 != null)
				{
					_1();
				}
				Singleton<EventManager>.Instance._0024sNb(EventID.LOGINAGENT_FAIL, ex.Message);
			}
		}, delegate
		{
			if (_1 != null)
			{
				_1();
			}
			Singleton<EventManager>.Instance._0024sNb(EventID.LOGINAGENT_FAIL, "Fail");
		});
	}

	public void HandleSDKError(string _1, bool _1 = false)
	{
		if (_1)
		{
			Logout();
		}
		Debug.LogError("Handle SDK Error: " + _1);
	}

	public void StartGame(string _1)
	{
		if (IsInit)
		{
			Debug.Log("[SDKProxy] StartGame: " + _1);
			PDSDK.Instance.StartGame(_1);
		}
		else
		{
			Debug.LogError("[SDKProxy] StartGame Fail: SDKProxy is not init! " + _1);
		}
	}

	public void DoBindPushAccount(string _1)
	{
		if (IsInit)
		{
			Debug.Log("[SDKProxy] DoBindPushAccount: " + _1);
			PDSDK.Instance.bindPushAccount(_1);
		}
	}

	public void DoSetExtData(string _1, string _1)
	{
		if (IsInit)
		{
			Debug.Log($"[SDKProxy] DoSetExtData: Key: {_1}  Value: {_1}");
			PDSDK.Instance.doSetExtData(_1, _1);
		}
		else
		{
			Debug.LogError("[SDKProxy] DoSetExtData Fail: SDKProxy is not init! ");
		}
	}

	public void UserCenter()
	{
		if (IsInit)
		{
			PDSDK.Instance.userCenter();
		}
	}

	public void WebInvestigation(int _1)
	{
		if (IsInit)
		{
			string text = $"{{\"tag\":\"{_1}\"}}";
			Debug.Log($"[SDKProxy]WebInvestigation: {text}  ");
			PDSDK.Instance.callWebView("title", 1, 3, "enq", text);
			PDSDK.m_eventDoQuestionSucceed = OnWebInvestigationSuccess;
			PDSDK.m_eventDoQuestionFailed = OnWebInvestigationFail;
		}
	}

	public void WebAction(string _1, string _1 = "", string _1 = "tag")
	{
		if (IsInit)
		{
			string text = "";
			if (!string.IsNullOrEmpty(_1))
			{
				text = $"{{\"{_1}\":\"{_1}\"}}";
			}
			Debug.Log($"[SDKProxy]WebAction: {text}  ");
			PDSDK.Instance.callWebView("title", 1, 3, _1, text);
			PDSDK.m_eventDoWebActionSucceed = OnWebActionSuccess;
			PDSDK.m_eventDoWebActionFailed = OnWebActionFail;
		}
	}

	public void WebAction(string _1, List<string> _1, List<string> _1)
	{
		if (!IsInit)
		{
			return;
		}
		string text = "";
		if (_1 != null && _1 != null && _1.Count == _1.Count)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			for (int i = 0; i < _1.Count; i++)
			{
				stringBuilder.Append($"\"{_1.get_Item(i)}\":\"{_1.get_Item(i)}\"");
				if (i != _1.Count - 1)
				{
					stringBuilder.Append(",");
				}
			}
			stringBuilder.Append("}");
			text = stringBuilder.ToString();
		}
		Debug.Log($"[SDKProxy]WebAction: {text}  ");
		PDSDK.Instance.callWebView("title", 1, 3, _1, text);
		PDSDK.m_eventDoWebActionSucceed = OnWebActionSuccess;
		PDSDK.m_eventDoWebActionFailed = OnWebActionFail;
	}

	public void AgreementShow()
	{
		if (IsInit)
		{
			Debug.Log("[SDKProxy]Agreement !");
			PDSDK.Instance.callWebView("title", 1, 3, "agreement", "");
		}
	}

	public void PrivacyShow()
	{
		if (IsInit)
		{
			Debug.Log("[SDKProxy]Agreement !");
			PDSDK.Instance.callWebView("title", 1, 3, "privacy", "");
		}
	}

	public void iOSRanking()
	{
		Debug.Log("[SDKProxy] iOSRanking");
		PDSDK.Instance.doOpenRequestReview();
	}

	public string SDKPushToken()
	{
		if (IsInit)
		{
			Debug.Log($"[SDKProxy]GetPustToken :{PDSDK.Instance.GetPustToken()}");
			return PDSDK.Instance.GetPustToken();
		}
		return "";
	}

	public int SDKDeviceType()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			return 2;
		}
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			return 1;
		}
		return 0;
	}

	public string GetWeiXinCode()
	{
		if (IsInit)
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
			{
				Debug.LogError("GetWeiXinCode: Failed to get ProjectLPlayerContext");
				return string.Empty;
			}
			return PDSDK.Instance.MakeRoleExchangeCode("61", "like", "1", projectUPlayerContext.GamePlayer._0024PeD());
		}
		return "";
	}

	public int GetSafeAreaY()
	{
		if (!IsInit)
		{
			return 0;
		}
		return PDSDK.Instance.getVerticalOffset();
	}

	public int GetSafeAreaX()
	{
		int systemWidth = Display.main.systemWidth;
		int systemHeight = Display.main.systemHeight;
		float num = 1.3333334f;
		if ((float)systemWidth * 1f / (float)systemHeight < num)
		{
			return 0;
		}
		if (SystemInfo.deviceModel == "samsung SM-X920")
		{
			return 0;
		}
		if (!IsInit)
		{
			return 0;
		}
		int horizontalOffset = PDSDK.Instance.getHorizontalOffset();
		return Mathf.Min(100, horizontalOffset);
	}

	public void Exit()
	{
		if (IsInit)
		{
			PDSDK.Instance.exit();
		}
	}

	public string GetStartGameOrCreateRoleJsonString(LoginUIServerInfo.ServerInfo _1, int _1)
	{
		JsonData jsonData = new JsonData();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			Debug.LogError("StartGameJsonString: Failed to get ProjectLPlayerContext");
			return string.Empty;
		}
		if (_1 == null)
		{
			Debug.LogError("StartGameJsonString: Failed to GetCurrentSelectServerInfo");
			return string.Empty;
		}
		if (string.IsNullOrEmpty(UserId))
		{
			Debug.LogError("StartGameJsonString: si.m_sdkPlatformUserID is null.");
			return string.Empty;
		}
		if (string.IsNullOrEmpty(projectUPlayerContext.GamePlayer._0024PeD()))
		{
			Debug.LogError("StartGameJsonString: pc.GetUserId() is null.");
			return string.Empty;
		}
		jsonData["RoleId"] = projectUPlayerContext.GamePlayer._0024PeD();
		jsonData["GameUid"] = UserId;
		jsonData["RoleLevel"] = projectUPlayerContext.GamePlayer._0024VdD().ToString();
		jsonData["ServerId"] = _1.m_serverId;
		jsonData["ServerName"] = _1.m_serverName;
		switch (_1)
		{
		case 0:
			jsonData["GameName"] = projectUPlayerContext.GamePlayer._0024UdD();
			break;
		case 1:
			jsonData["RoleName"] = "无";
			break;
		case 2:
			jsonData["RoleName"] = (projectUPlayerContext.GamePlayer._0024gED() ? projectUPlayerContext.GamePlayer._0024UdD() : "无");
			break;
		}
		jsonData["Balance"] = projectUPlayerContext.GamePlayer._0024BeD(CurrencyType.CurrencyType_Crystal);
		jsonData["PartyName"] = "";
		jsonData["VipLevel"] = 0;
		jsonData["PushInfo"] = string.Empty;
		if (_1 == 0 || _1 == 1)
		{
			jsonData["RoleCreateTime"] = CommonUtility.UnixTimeStampFrom(projectUPlayerContext.GamePlayer._0024DDD().ToUniversalTime());
		}
		return jsonData.ToJson();
	}

	public void Event(int _1, string _1 = "")
	{
		if (IsInit)
		{
			Debug.Log($"[SDKProxy]SDK Event: ID: {_1}  Content: {_1}");
			PDSDK.Instance.printGameEventLog(_1.ToString(), _1);
		}
	}

	public void Event(string _1, string _1 = "")
	{
		if (IsInit)
		{
			Debug.Log($"[SDKProxy]SDK Event: ID: {_1}  Content: {_1}");
			PDSDK.Instance.printGameEventLog(_1, _1);
		}
	}

	public string GetPushToken()
	{
		if (IsInit)
		{
			return PDSDK.Instance.GetPustToken();
		}
		return "";
	}

	public string GetChannelID()
	{
		if (IsInit)
		{
			return PDSDK.Instance.getChannelID();
		}
		return "";
	}

	public string GetEcid()
	{
		if (IsInit)
		{
			return PDSDK.Instance.getECID();
		}
		return "";
	}

	public string GetOperatorData()
	{
		if (IsInit && PDSDK.Instance.m_LoginResult.Count >= 5)
		{
			return PDSDK.Instance.m_LoginResult.get_Item(4);
		}
		return "";
	}

	public bool IsOfficalSDK()
	{
		if (IsInit && GetChannelID() == "1000000002")
		{
			return true;
		}
		return false;
	}

	public void StartQRLogin()
	{
		if (IsInit)
		{
			PDSDK.Instance.doStartQRLogin("TianDiJie");
		}
	}

	public void ScreenRecord(bool _1)
	{
	}

	public void ScreenLive()
	{
	}

	public void SDKRedPointNotify(int _1, string _1)
	{
		if (IsInit)
		{
			Debug.Log($"[SDKProxy] SDKRedPointNotify  SDKRedPointNotify {_1} {_1}");
			PDSDK.Instance.noticeCenterState(_1, _1);
		}
	}

	public void CallCustomServiceWeb()
	{
		if (IsInit)
		{
			string text = "{\"orientation\":\"portrait\"}";
			Debug.Log($"[SDKProxy] CallCustomServiceWeb customParams={text}!");
			PDSDK.Instance.callWebView("title", 1, 3, "faq", text);
		}
	}

	public void UploadBattleLog(string _1, bool _1 = true)
	{
		string text = string.Format("{0}?{1}={2}&{3}={4}&{5}={6}", "http://game-sdkbi.zlongame.com:9081/pd-bi-log-service/UploadHttpServlet", "appkey", "1571725187985", "type", _1 ? "fight" : "battlereport", "log", _1);
		Debug.Log($"[SDKProxy] UploadBattleLog start {text}");
		mUploadBattleLog = MonoSingleton<HttpManager>.Instance._0024Mob(text, 10);
		MonoSingleton<HttpManager>.Instance._0024Nob(mUploadBattleLog, PDSDK_OnUploadBattleLogSuccess, PDSDK_OnUploadBattleLogFail);
	}

	public void DoOpenURI(string _1)
	{
		PDSDK.Instance.doOpenURI(_1);
	}

	private void PDSK_OnLoginCB(bool _1)
	{
		if (_1)
		{
			Debug.Log("[SDKProxy]SDK Login Success!");
			meState = E_STATE.E_LOGIN;
			Singleton<EventManager>.Instance._0024sNb(EventID.SDK_LOGIN_SUCCESS, PDSDK.Instance.m_LoginResult);
			PDSDK.Instance.doOpenCertification();
		}
		else
		{
			Debug.LogError("SDK Login Error!");
			Singleton<EventManager>.Instance._0024sNb(EventID.SDK_LOGIN_FAIL, PDSDK.GetLastErrorMsg());
		}
	}

	public void PDSK_OnLogoutCB(bool _1)
	{
		if (GetSwitchUser())
		{
			if (_1)
			{
				Debug.Log("[SDKProxy]SDK Logout Success!");
				meState = E_STATE.E_INIT;
				Singleton<EventManager>.Instance._0024RNb(EventID.SDK_LOGOUT_SUCCESS);
			}
			else
			{
				Debug.LogError("SDK Logout Error!");
				Singleton<EventManager>.Instance._0024sNb(EventID.SDK_LOGOUT_FAIL, PDSDK.GetLastErrorMsg());
			}
		}
		else if (_1)
		{
			Debug.Log("[SDKProxy]SDK Logout Success From Other SDK!");
			if (Singleton<ProjectUGameStateMachine>.Instance._0024dOb() == ProjectUGameStateMachine.E_GAMESTATE.E_LOGIN)
			{
				Debug.Log("[SDKProxy]SDK Logout Success From Other SDK! In Login Menu");
				meState = E_STATE.E_INIT;
				Login();
			}
			else
			{
				LoginUITask.ReturnToLoginTask();
				meState = E_STATE.E_INIT;
				LoginUITask.m_isReturnToLoginAndLogin = true;
			}
			Singleton<EventManager>.Instance._0024RNb(EventID.SDK_LOGOUT_SUCCESS);
		}
		else
		{
			Debug.LogError("SDK Logout Error From Other SDK!");
			Singleton<EventManager>.Instance._0024sNb(EventID.SDK_LOGOUT_FAIL, PDSDK.GetLastErrorMsg());
		}
	}

	private void PDSDK_OnInitCB(bool _1)
	{
		if (_1)
		{
			Debug.Log("[SDKProxy]SDK Init Success!");
			if (meState == E_STATE.E_UN_INIT)
			{
				meState = E_STATE.E_INIT;
				PDSDK.Instance.m_eventLoginCallback += PDSK_OnLoginCB;
				PDSDK.Instance.m_eventLogoutCallback += PDSK_OnLogoutCB;
				PDSDK.Instance.EventOnQRLoginCallBack += PDSDK_OnQRLoginCB;
				PDSDK.Instance.eventSwitchUserSuccessCallback += PDSDK_OnSwitchUserCB;
				PDSDK.Instance.EventOnNoticeCenterStateSuccess += PDSDK_OnNoticeCenterStateSuccess;
				PDSDK.Instance.EventOnNoticeCenterStateFailed += PDSDK_OnNoticeCenterStateFail;
				PDSDK.Instance.m_eventDoWebFaqCB = PDSDK_OnWebFaqCB;
				PDSDK.Instance.m_eventOnPayCallback += PDSDK_OnOnPaySuccess;
				PDSDK.Instance.m_eventOnMemoryWarning += PDSDK_OnLowMemory;
				Event(1);
			}
			Singleton<EventManager>.Instance._0024RNb(EventID.SDK_INIT_SUCCESS);
		}
		else
		{
			Debug.LogError("[SDKProxy]SDK Init Error!");
			Singleton<EventManager>.Instance._0024sNb(EventID.SDK_INIT_FAIL, PDSDK.GetLastErrorMsg());
		}
	}

	private void PDSDK_OnQRLoginCB(bool _1)
	{
		if (_1)
		{
			Debug.Log("[SDKProxy]SDK QRCODE Success!");
			Singleton<EventManager>.Instance._0024RNb(EventID.SDK_QRCODE_SUCCESS);
		}
		else
		{
			Debug.LogError("[SDKProxy]SDK QRCODE Error!");
			Singleton<EventManager>.Instance._0024sNb(EventID.SDK_QRCODE_FAIL, PDSDK.GetLastErrorMsg());
		}
	}

	private void PDSDK_OnSwitchUserCB(bool _1)
	{
		if (_1)
		{
			Debug.Log("[SDKProxy]SDK Switch User Success!");
			GameManager.Instance.Return2Login(_1: true);
			PDSK_OnLoginCB(_1: true);
			Singleton<EventManager>.Instance._0024RNb(EventID.SDK_SWITCHUSER_SUCCESS);
		}
		else
		{
			Debug.LogError("SDK Switch User Error!");
			Singleton<EventManager>.Instance._0024sNb(EventID.SDK_SWITCHUSER_FAIL, PDSDK.GetLastErrorMsg());
		}
	}

	private void OnLoginAgentSuccess(UnityWebRequest _1)
	{
		try
		{
			JsonData jsonData = JsonMapper.ToObject(_1.downloadHandler.text);
			string text = jsonData["status"].ToString();
			Debug.Log("[SDKProxy] OnLoginAgentSuccess: " + _1.downloadHandler.text);
			if (text == "ok")
			{
				PlatformName = jsonData["platformName"].ToString();
				UserId = jsonData["userId"].ToString();
				Token = jsonData["token"].ToString();
				meState = E_STATE.E_LOGIN_AGENT;
				Debug.Log("[SDKProxy]SDK LoginAgent Success!");
				Singleton<EventManager>.Instance._0024RNb(EventID.LOGINAGENT_SUCCESS);
				Event(4);
				Event(7);
			}
			else
			{
				string text2 = jsonData["error"].ToString();
				HandleSDKError(text2);
				Singleton<EventManager>.Instance._0024sNb(EventID.LOGINAGENT_FAIL, text2);
			}
		}
		catch (Exception ex)
		{
			HandleSDKError(ex.Message, _1: true);
			Singleton<EventManager>.Instance._0024sNb(EventID.LOGINAGENT_FAIL, ex.Message);
		}
	}

	private void OnLoginAgentFail(UnityWebRequest _1)
	{
		Debug.LogError("[SDKProxy] OnLoginAgentFail: " + _1.error);
		HandleSDKError(_1.error);
		Singleton<EventManager>.Instance._0024sNb(EventID.LOGINAGENT_FAIL, _1.error);
	}

	private void OnWebInvestigationSuccess()
	{
		Debug.Log("[SDKProxy] OnWebInvestigationSuccess");
		Singleton<EventManager>.Instance._0024sNb(EventID.SDK_QUESTION_SUCCESS, "");
	}

	private void OnWebInvestigationFail()
	{
		Debug.LogError("[SDKProxy] OnWebInvestigationFail");
		Singleton<EventManager>.Instance._0024sNb(EventID.SDK_QUESTION_FAIL, "");
	}

	private void OnWebActionSuccess(string _1)
	{
		Debug.Log($"[SDKProxy] {_1} OnWebActionSuccess");
		Singleton<EventManager>.Instance._0024sNb(EventID.SDK_WEBACTION_SUCCESS, _1);
	}

	private void OnWebActionFail(string _1)
	{
		Debug.Log($"[SDKProxy] {_1} OnWebActionFail");
		Singleton<EventManager>.Instance._0024sNb(EventID.SDK_WEBACTION_FAIL, _1);
	}

	private void PDSDK_OnNoticeCenterStateSuccess(string _1)
	{
		Debug.Log($"[SDKProxy] PDSDK_OnNoticeCenterStateSuccess {_1}");
		Singleton<EventManager>.Instance._0024sNb(EventID.SDK_NOTIFY_REDPOINT_SUCCESS, _1);
	}

	private void PDSDK_OnNoticeCenterStateFail(string _1)
	{
		Debug.Log($"[SDKProxy] PDSDK_OnNoticeCenterStateFail {_1}");
		Singleton<EventManager>.Instance._0024sNb(EventID.SDK_NOTIFY_REDPOINT_FAIL, _1);
	}

	private void PDSDK_OnWebFaqCB(bool _1)
	{
		Debug.Log($"[SDKProxy] PDSDK_OnWebFaqCB {_1}");
		Singleton<EventManager>.Instance._0024sNb(EventID.SDK_WEBFAQ_CB, _1);
	}

	private void PDSDK_OnUploadBattleLogSuccess(UnityWebRequest _1)
	{
		Debug.Log($"[SDKProxy] OnUploadBattleLogSuccess {_1.downloadHandler.text}");
		Singleton<EventManager>.Instance._0024sNb(EventID.SDK_UPLOADBATTLELOG_SUCCESS, _1.downloadHandler.text);
	}

	private void PDSDK_OnUploadBattleLogFail(UnityWebRequest _1)
	{
		Debug.Log($"[SDKProxy] OnUploadBattleLogFail {_1.error}");
		Singleton<EventManager>.Instance._0024RNb(EventID.SDK_UPLOADBATTLELOG_FAIL);
	}

	public void Share(int _1, int _1 = 0, int _1 = 0, ulong _1 = 0uL, Action _1 = null)
	{
		Debug.Log($"UIUtility:Share Platform:{_1} heroId:{_1} archiveId:{_1} operationalActivityInstanceId:{_1}");
		string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShareTile);
		string text2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShareContent);
		string text3 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShareTitleUrl);
		string text4 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShareSiteUrl);
		string text5 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShareUrl);
		JsonData jsonData = new JsonData();
		if (!IsOfficalSDK())
		{
			text2.Replace(text4, "");
			text.Replace(text4, "");
			text3 = "";
		}
		jsonData["Title"] = text;
		jsonData["TitleUrl"] = text3;
		if (_1 == 3)
		{
			jsonData["Text"] = text2;
		}
		else
		{
			jsonData["Text"] = "";
		}
		jsonData["ImagePath"] = Application.temporaryCachePath + "/ShareImage.jpg";
		jsonData["thumbImagePath"] = Application.temporaryCachePath + "/ThumbShareImage.jpg";
		jsonData["SiteUrl"] = text4;
		jsonData["Url"] = text5;
		jsonData["shareType"] = 2;
		jsonData["sharePlatform"] = _1;
		PDSDK.Instance.doshare(jsonData.ToJson());
	}

	public void SetPayItemPrice(double _1)
	{
		mdPrice = _1;
	}

	private void PDSDK_OnOnPaySuccess(bool _1)
	{
		if (_1)
		{
			Event("AD_purchase", mdPrice.ToString("F2"));
		}
	}

	private void PDSDK_OnLowMemory()
	{
		ResourceManager.Instance.LowMemoryCallBack();
	}
}
