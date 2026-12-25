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
			PDSDK_OnInitCB(p1: true);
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

	private static void SetSwitchUser(bool p1)
	{
		mbSwitchUser = p1;
	}

	public IEnumerator SwitchUser()
	{
		if (meState == E_STATE.E_LOGIN || meState == E_STATE.E_LOGIN_AGENT)
		{
			SetSwitchUser(p1: true);
			Logout();
		}
		while (meState != E_STATE.E_INIT)
		{
			yield return new WaitForSeconds(0.1f);
		}
		yield return new WaitForSeconds(0.3f);
		Login();
		SetSwitchUser(p1: false);
	}

	public void LoginAgent(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			Debug.LogError("[SDKProxy]Login Agent Url is NULL!!");
			return;
		}
		if (PDSDK.Instance.m_LoginResult.Count < 3)
		{
			Debug.LogError("[SDKProxy]Login Agent m_LoginResult is error!!");
			return;
		}
		string text = string.Format("{0}?{1}={2}&{3}={4}&{5}={6}&{7}={8}", p1, "opcode", WWW.EscapeURL(PDSDK.Instance.m_LoginResult.get_Item(1)), "channelId", WWW.EscapeURL(PDSDK.Instance.m_LoginResult.get_Item(2)), "data", WWW.EscapeURL(PDSDK.Instance.m_LoginResult.get_Item(0)), "deviceId", WWW.EscapeURL(PDSDK.Instance.GetDeviceID()));
		Debug.Log($"[SDKProxy] LoginAgent start {text}");
		mLoginAgentRequest = MonoSingleton<HttpManager>.Instance._0024wOb(text, 10);
		MonoSingleton<HttpManager>.Instance._0024xOb(mLoginAgentRequest, OnLoginAgentSuccess, OnLoginAgentFail);
	}

	public void LoginAgentWithCB(string p1, Action p2, Action p3)
	{
		if (string.IsNullOrEmpty(p1))
		{
			Debug.LogError("[SDKProxy]Login Agent Url is NULL!!");
			if (p3 != null)
			{
				p3();
			}
			return;
		}
		if (PDSDK.Instance.m_LoginResult.Count < 3)
		{
			Debug.LogError("[SDKProxy]Login Agent m_LoginResult is error!!");
			if (p3 != null)
			{
				p3();
			}
			return;
		}
		string text = string.Format("{0}?{1}={2}&{3}={4}&{5}={6}&{7}={8}", p1, "opcode", WWW.EscapeURL(PDSDK.Instance.m_LoginResult.get_Item(1)), "channelId", WWW.EscapeURL(PDSDK.Instance.m_LoginResult.get_Item(2)), "data", WWW.EscapeURL(PDSDK.Instance.m_LoginResult.get_Item(0)), "deviceId", WWW.EscapeURL(PDSDK.Instance.GetDeviceID()));
		Debug.Log($"[SDKProxy] LoginAgent start {text}");
		mLoginAgentRequest = MonoSingleton<HttpManager>.Instance._0024wOb(text, 10);
		MonoSingleton<HttpManager>.Instance._0024xOb(mLoginAgentRequest, (UnityWebRequest unityWebRequest) =>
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
					if (p2 != null)
					{
						p2();
					}
					Event(4);
					Event(7);
				}
				else
				{
					string text3 = jsonData["error"].ToString();
					HandleSDKError(text3);
					if (p3 != null)
					{
						p3();
					}
					Singleton<EventManager>.Instance._0024BOb(EventID.LOGINAGENT_FAIL, text3);
				}
			}
			catch (Exception ex)
			{
				HandleSDKError(ex.Message, p2: true);
				if (p3 != null)
				{
					p3();
				}
				Singleton<EventManager>.Instance._0024BOb(EventID.LOGINAGENT_FAIL, ex.Message);
			}
		}, (UnityWebRequest unityWebRequest) =>
		{
			if (p3 != null)
			{
				p3();
			}
			Singleton<EventManager>.Instance._0024BOb(EventID.LOGINAGENT_FAIL, "Fail");
		});
	}

	public void HandleSDKError(string p1, bool p2 = false)
	{
		if (p2)
		{
			Logout();
		}
		Debug.LogError("Handle SDK Error: " + p1);
	}

	public void StartGame(string p1)
	{
		if (IsInit)
		{
			Debug.Log("[SDKProxy] StartGame: " + p1);
			PDSDK.Instance.StartGame(p1);
		}
		else
		{
			Debug.LogError("[SDKProxy] StartGame Fail: SDKProxy is not init! " + p1);
		}
	}

	public void DoBindPushAccount(string p1)
	{
		if (IsInit)
		{
			Debug.Log("[SDKProxy] DoBindPushAccount: " + p1);
			PDSDK.Instance.bindPushAccount(p1);
		}
	}

	public void DoSetExtData(string p1, string p2)
	{
		if (IsInit)
		{
			Debug.Log($"[SDKProxy] DoSetExtData: Key: {p1}  Value: {p2}");
			PDSDK.Instance.doSetExtData(p1, p2);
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

	public void WebInvestigation(int p1)
	{
		if (IsInit)
		{
			string text = $"{{\"tag\":\"{p1}\"}}";
			Debug.Log($"[SDKProxy]WebInvestigation: {text}  ");
			PDSDK.Instance.callWebView("title", 1, 3, "enq", text);
			PDSDK.m_eventDoQuestionSucceed = OnWebInvestigationSuccess;
			PDSDK.m_eventDoQuestionFailed = OnWebInvestigationFail;
		}
	}

	public void WebAction(string p1, string p2 = "", string p3 = "tag")
	{
		if (IsInit)
		{
			string text = "";
			if (!string.IsNullOrEmpty(p2))
			{
				text = $"{{\"{p3}\":\"{p2}\"}}";
			}
			Debug.Log($"[SDKProxy]WebAction: {text}  ");
			PDSDK.Instance.callWebView("title", 1, 3, p1, text);
			PDSDK.m_eventDoWebActionSucceed = OnWebActionSuccess;
			PDSDK.m_eventDoWebActionFailed = OnWebActionFail;
		}
	}

	public void WebAction(string p1, List<string> p2, List<string> p3)
	{
		if (!IsInit)
		{
			return;
		}
		string text = "";
		if (p3 != null && p2 != null && p3.Count == p2.Count)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			for (int i = 0; i < p3.Count; i++)
			{
				stringBuilder.Append($"\"{p2.get_Item(i)}\":\"{p3.get_Item(i)}\"");
				if (i != p3.Count - 1)
				{
					stringBuilder.Append(",");
				}
			}
			stringBuilder.Append("}");
			text = stringBuilder.ToString();
		}
		Debug.Log($"[SDKProxy]WebAction: {text}  ");
		PDSDK.Instance.callWebView("title", 1, 3, p1, text);
		PDSDK.m_eventDoWebActionSucceed = OnWebActionSuccess;
		PDSDK.m_eventDoWebActionFailed = OnWebActionFail;
	}

	public void AgreementShow()
	{
		Application.OpenURL(msAgreement);
	}

	public void PrivacyShow()
	{
		Application.OpenURL(msPrivacy);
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
			return PDSDK.Instance.MakeRoleExchangeCode("61", "like", "1", projectUPlayerContext.GamePlayer._0024qkD());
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
		return PDSDK.Instance.getHorizontalOffset();
	}

	public void Exit()
	{
		if (IsInit)
		{
			PDSDK.Instance.exit();
		}
	}

	public string GetStartGameOrCreateRoleJsonString(LoginUIServerInfo.ServerInfo p1, int p2)
	{
		JsonData jsonData = new JsonData();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			Debug.LogError("StartGameJsonString: Failed to get ProjectLPlayerContext");
			return string.Empty;
		}
		if (p1 == null)
		{
			Debug.LogError("StartGameJsonString: Failed to GetCurrentSelectServerInfo");
			return string.Empty;
		}
		if (string.IsNullOrEmpty(UserId))
		{
			Debug.LogError("StartGameJsonString: si.m_sdkPlatformUserID is null.");
			return string.Empty;
		}
		if (string.IsNullOrEmpty(projectUPlayerContext.GamePlayer._0024qkD()))
		{
			Debug.LogError("StartGameJsonString: pc.GetUserId() is null.");
			return string.Empty;
		}
		jsonData["RoleId"] = projectUPlayerContext.GamePlayer._0024qkD();
		jsonData["GameUid"] = UserId;
		jsonData["RoleLevel"] = projectUPlayerContext.GamePlayer._0024wjD().ToString();
		jsonData["ServerId"] = p1.m_serverId;
		jsonData["ServerName"] = p1.m_serverName;
		switch (p2)
		{
		case 0:
			jsonData["GameName"] = projectUPlayerContext.GamePlayer._0024vjD();
			break;
		case 1:
			jsonData["RoleName"] = "无";
			break;
		case 2:
			jsonData["RoleName"] = (projectUPlayerContext.GamePlayer._0024GKD() ? projectUPlayerContext.GamePlayer._0024vjD() : "无");
			break;
		}
		jsonData["Balance"] = projectUPlayerContext.GamePlayer._0024ckD(CurrencyType.CurrencyType_Crystal);
		jsonData["PartyName"] = "";
		jsonData["VipLevel"] = 0;
		jsonData["PushInfo"] = string.Empty;
		if (p2 == 0 || p2 == 1)
		{
			jsonData["RoleCreateTime"] = CommonUtility.UnixTimeStampFrom(projectUPlayerContext.GamePlayer._0024eJD().ToUniversalTime());
		}
		return jsonData.ToJson();
	}

	public void Event(int p1, string p2 = "")
	{
		if (IsInit)
		{
			Debug.Log($"[SDKProxy]SDK Event: ID: {p1}  Content: {p2}");
			PDSDK.Instance.printGameEventLog(p1.ToString(), p2);
		}
	}

	public void Event(string p1, string p2 = "")
	{
		if (IsInit)
		{
			Debug.Log($"[SDKProxy]SDK Event: ID: {p1}  Content: {p2}");
			PDSDK.Instance.printGameEventLog(p1, p2);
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

	public void ScreenRecord(bool p1)
	{
	}

	public void ScreenLive()
	{
	}

	public void SDKRedPointNotify(int p1, string p2)
	{
		if (IsInit)
		{
			Debug.Log($"[SDKProxy] SDKRedPointNotify  SDKRedPointNotify {p1} {p2}");
			PDSDK.Instance.noticeCenterState(p1, p2);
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

	public void UploadBattleLog(string p1, bool p2 = true)
	{
		string text = string.Format("{0}?{1}={2}&{3}={4}&{5}={6}", "http://game-sdkbi.zlongame.com:9081/pd-bi-log-service/UploadHttpServlet", "appkey", "1571725187985", "type", p2 ? "fight" : "battlereport", "log", p1);
		Debug.Log($"[SDKProxy] UploadBattleLog start {text}");
		mUploadBattleLog = MonoSingleton<HttpManager>.Instance._0024wOb(text, 10);
		MonoSingleton<HttpManager>.Instance._0024xOb(mUploadBattleLog, PDSDK_OnUploadBattleLogSuccess, PDSDK_OnUploadBattleLogFail);
	}

	public void DoOpenURI(string p1)
	{
		PDSDK.Instance.doOpenURI(p1);
	}

	private void PDSK_OnLoginCB(bool p1)
	{
		if (p1)
		{
			Debug.Log("[SDKProxy]SDK Login Success!");
			meState = E_STATE.E_LOGIN;
			Singleton<EventManager>.Instance._0024BOb(EventID.SDK_LOGIN_SUCCESS, PDSDK.Instance.m_LoginResult);
			PDSDK.Instance.doOpenCertification();
		}
		else
		{
			Debug.LogError("SDK Login Error!");
			Singleton<EventManager>.Instance._0024BOb(EventID.SDK_LOGIN_FAIL, PDSDK.GetLastErrorMsg());
		}
	}

	public void PDSK_OnLogoutCB(bool p1)
	{
		if (GetSwitchUser())
		{
			if (p1)
			{
				Debug.Log("[SDKProxy]SDK Logout Success!");
				meState = E_STATE.E_INIT;
				Singleton<EventManager>.Instance._0024bOb(EventID.SDK_LOGOUT_SUCCESS);
			}
			else
			{
				Debug.LogError("SDK Logout Error!");
				Singleton<EventManager>.Instance._0024BOb(EventID.SDK_LOGOUT_FAIL, PDSDK.GetLastErrorMsg());
			}
		}
		else if (p1)
		{
			Debug.Log("[SDKProxy]SDK Logout Success From Other SDK!");
			if (Singleton<ProjectUGameStateMachine>.Instance._0024opb() == ProjectUGameStateMachine.E_GAMESTATE.E_LOGIN)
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
			Singleton<EventManager>.Instance._0024bOb(EventID.SDK_LOGOUT_SUCCESS);
		}
		else
		{
			Debug.LogError("SDK Logout Error From Other SDK!");
			Singleton<EventManager>.Instance._0024BOb(EventID.SDK_LOGOUT_FAIL, PDSDK.GetLastErrorMsg());
		}
	}

	private void PDSDK_OnInitCB(bool p1)
	{
		if (p1)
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
			Singleton<EventManager>.Instance._0024bOb(EventID.SDK_INIT_SUCCESS);
		}
		else
		{
			Debug.LogError("[SDKProxy]SDK Init Error!");
			Singleton<EventManager>.Instance._0024BOb(EventID.SDK_INIT_FAIL, PDSDK.GetLastErrorMsg());
		}
	}

	private void PDSDK_OnQRLoginCB(bool p1)
	{
		if (p1)
		{
			Debug.Log("[SDKProxy]SDK QRCODE Success!");
			Singleton<EventManager>.Instance._0024bOb(EventID.SDK_QRCODE_SUCCESS);
		}
		else
		{
			Debug.LogError("[SDKProxy]SDK QRCODE Error!");
			Singleton<EventManager>.Instance._0024BOb(EventID.SDK_QRCODE_FAIL, PDSDK.GetLastErrorMsg());
		}
	}

	private void PDSDK_OnSwitchUserCB(bool p1)
	{
		if (p1)
		{
			Debug.Log("[SDKProxy]SDK Switch User Success!");
			GameManager.Instance.Return2Login(p1: true);
			PDSK_OnLoginCB(p1: true);
			Singleton<EventManager>.Instance._0024bOb(EventID.SDK_SWITCHUSER_SUCCESS);
		}
		else
		{
			Debug.LogError("SDK Switch User Error!");
			Singleton<EventManager>.Instance._0024BOb(EventID.SDK_SWITCHUSER_FAIL, PDSDK.GetLastErrorMsg());
		}
	}

	private void OnLoginAgentSuccess(UnityWebRequest p1)
	{
		try
		{
			JsonData jsonData = JsonMapper.ToObject(p1.downloadHandler.text);
			string text = jsonData["status"].ToString();
			Debug.Log("[SDKProxy] OnLoginAgentSuccess: " + p1.downloadHandler.text);
			if (text == "ok")
			{
				PlatformName = jsonData["platformName"].ToString();
				UserId = jsonData["userId"].ToString();
				Token = jsonData["token"].ToString();
				meState = E_STATE.E_LOGIN_AGENT;
				Debug.Log("[SDKProxy]SDK LoginAgent Success!");
				Singleton<EventManager>.Instance._0024bOb(EventID.LOGINAGENT_SUCCESS);
				Event(4);
				Event(7);
			}
			else
			{
				string text2 = jsonData["error"].ToString();
				HandleSDKError(text2);
				Singleton<EventManager>.Instance._0024BOb(EventID.LOGINAGENT_FAIL, text2);
			}
		}
		catch (Exception ex)
		{
			HandleSDKError(ex.Message, p2: true);
			Singleton<EventManager>.Instance._0024BOb(EventID.LOGINAGENT_FAIL, ex.Message);
		}
	}

	private void OnLoginAgentFail(UnityWebRequest p1)
	{
		Debug.LogError("[SDKProxy] OnLoginAgentFail: " + p1.error);
		HandleSDKError(p1.error);
		Singleton<EventManager>.Instance._0024BOb(EventID.LOGINAGENT_FAIL, p1.error);
	}

	private void OnWebInvestigationSuccess()
	{
		Debug.Log("[SDKProxy] OnWebInvestigationSuccess");
		Singleton<EventManager>.Instance._0024BOb(EventID.SDK_QUESTION_SUCCESS, "");
	}

	private void OnWebInvestigationFail()
	{
		Debug.LogError("[SDKProxy] OnWebInvestigationFail");
		Singleton<EventManager>.Instance._0024BOb(EventID.SDK_QUESTION_FAIL, "");
	}

	private void OnWebActionSuccess(string p1)
	{
		Debug.Log($"[SDKProxy] {p1} OnWebActionSuccess");
		Singleton<EventManager>.Instance._0024BOb(EventID.SDK_WEBACTION_SUCCESS, p1);
	}

	private void OnWebActionFail(string p1)
	{
		Debug.Log($"[SDKProxy] {p1} OnWebActionFail");
		Singleton<EventManager>.Instance._0024BOb(EventID.SDK_WEBACTION_FAIL, p1);
	}

	private void PDSDK_OnNoticeCenterStateSuccess(string p1)
	{
		Debug.Log($"[SDKProxy] PDSDK_OnNoticeCenterStateSuccess {p1}");
		Singleton<EventManager>.Instance._0024BOb(EventID.SDK_NOTIFY_REDPOINT_SUCCESS, p1);
	}

	private void PDSDK_OnNoticeCenterStateFail(string p1)
	{
		Debug.Log($"[SDKProxy] PDSDK_OnNoticeCenterStateFail {p1}");
		Singleton<EventManager>.Instance._0024BOb(EventID.SDK_NOTIFY_REDPOINT_FAIL, p1);
	}

	private void PDSDK_OnWebFaqCB(bool p1)
	{
		Debug.Log($"[SDKProxy] PDSDK_OnWebFaqCB {p1}");
		Singleton<EventManager>.Instance._0024BOb(EventID.SDK_WEBFAQ_CB, p1);
	}

	private void PDSDK_OnUploadBattleLogSuccess(UnityWebRequest p1)
	{
		Debug.Log($"[SDKProxy] OnUploadBattleLogSuccess {p1.downloadHandler.text}");
		Singleton<EventManager>.Instance._0024BOb(EventID.SDK_UPLOADBATTLELOG_SUCCESS, p1.downloadHandler.text);
	}

	private void PDSDK_OnUploadBattleLogFail(UnityWebRequest p1)
	{
		Debug.Log($"[SDKProxy] OnUploadBattleLogFail {p1.error}");
		Singleton<EventManager>.Instance._0024bOb(EventID.SDK_UPLOADBATTLELOG_FAIL);
	}

	public void Share(int p1, int p2 = 0, int p3 = 0, ulong p4 = 0uL, Action p5 = null)
	{
		Debug.Log($"UIUtility:Share Platform:{p1} heroId:{p2} archiveId:{p3} operationalActivityInstanceId:{p4}");
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CanNotShareOnWindows);
		p5?.Invoke();
	}

	public void SetPayItemPrice(double p1)
	{
		mdPrice = p1;
	}

	private void PDSDK_OnOnPaySuccess(bool p1)
	{
		if (p1)
		{
			Event("AD_purchase", mdPrice.ToString("F2"));
		}
	}

	private void PDSDK_OnLowMemory()
	{
		ResourceManager.Instance.LowMemoryCallBack();
	}
}
