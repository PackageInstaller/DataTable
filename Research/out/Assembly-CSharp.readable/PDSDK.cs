using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.SDK;
using UnityEngine;

public class PDSDK : MonoBehaviour
{
	private enum SdkLoginType
	{
		ZiLongGame,
		Huawei
	}

	public struct LoginSuccessMsg(string p1, string p2, string p3, string p4)
	{
		public string data = p1;

		public string opcode = p2;

		public string channel_id = p3;

		public string customparams = p4;

		public static LoginSuccessMsg Parse(string p1)
		{
			JsonData jsonData = JsonMapper.ToObject(p1);
			return new LoginSuccessMsg((string)jsonData["data"], (string)jsonData["opcode"], (string)jsonData["channel_id"], (string)jsonData["customparams"]);
		}
	}

	public Action<bool> m_eventInitCallback;

	public Action<bool> m_eventOnGetProductsList;

	public Action m_eventOnAllowBuySubscription;

	public static Action m_eventDoQuestionSucceed;

	public static Action m_eventDoQuestionFailed;

	public static Action<string> m_eventDoWebActionSucceed;

	public static Action<string> m_eventDoWebActionFailed;

	public Action<bool> m_eventDoWebFaqCB;

	public static Action<string> m_eventDoWebInvestigationSucceed;

	public static Action<string> m_eventDoWebInvestigationFail;

	public Action<string, string> EventOnCheckGiftCardItemInfoSuccess;

	public List<string> m_LoginResult = new List<string>();

	private bool _isLogining;

	private bool _isInit;

	private bool _isExitSuccess;

	private SdkLoginType m_loginType;

	public const string CenterState_Info = "root_info";

	public Dictionary<string, DateTime> nextNoticeCenterStateTimeDic = new Dictionary<string, DateTime>();

	public Dictionary<string, JsonData> noticeCenterStateInfoDic = new Dictionary<string, JsonData>();

	public bool isDebug;

	public bool isVerfy;

	public bool IsShowCommandUI;

	public string m_promotingPayGoodsRegisterId;

	public string stringToEdit = "";

	public const string CUSTOMPARAMS = "TianDiJie";

	public GameObject CommondUIPrefab;

	public static JsonData goodlistjson;

	private string url = "";

	private string fileID = "";

	private static bool isLogin;

	private static PDSDK _instance;

	public Action m_onLogoutMsgBoxCanceled;

	public const string RecordPermission = "record";

	public const string CameraPermission = "camera";

	private static string msLastErrorMsg;

	public bool isInit => _isInit;

	public bool IsExitSuccess => _isExitSuccess;

	public bool IsHuaWeiLoginType => m_loginType == SdkLoginType.Huawei;

	public static bool IsLogin => isLogin;

	public static PDSDK Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = UnityEngine.Object.FindObjectOfType<PDSDK>();
				if (_instance == null)
				{
					_instance = new GameObject("PDSDKMain").AddComponent<PDSDK>();
				}
			}
			return _instance;
		}
	}

	public event Action EventOnForceUpdate;

	public event Action<bool> m_eventLoginCallback;

	public event Action<bool> m_eventLogoutCallback;

	public event Action m_eventOnMemoryWarning;

	public event Action<bool> eventSwitchUserSuccessCallback;

	public event Action<bool> m_eventOnPayCallback;

	public event Action m_eventOnPayCancel;

	public event Action<string> m_eventOnSDKPromotingPaySuccess;

	public event Action m_eventOnSDKPromotingPayCancel;

	public event Action<bool> EventOnDoShareCallBack;

	public event Action EventOnDoShareCancel;

	public event Action<string> EventOnNoticeCenterStateSuccess;

	public event Action<string> EventOnNoticeCenterStateFailed;

	public event Action EventOnInfoWebViewSuccess;

	public event Action EventOnBindGuestEnd;

	public event Action<bool> EventOnQRLoginCallBack;

	public event Action EventOnRedirectToWebsiteEnd;

	public event Action<bool> EventOnSaveImageRet;

	public event Action<string, int> EventSingleFileDownloadSuccess;

	private void Awake()
	{
		_instance = this;
		if (IsShowCommandUI && !(null == CommondUIPrefab))
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(CommondUIPrefab);
			gameObject.transform.SetParent(transform, worldPositionStays: false);
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.SetSiblingIndex(0);
		}
	}

	public void Init()
	{
		Debug.Log("Start PC PDSDK init");
		PDSDK_PC.Init();
		BuglyAgent.EnableExceptionHandler();
	}

	private void Update()
	{
		PDSDK_PC.Update();
	}

	public void Login(string p1)
	{
		if (_isLogining)
		{
			Debug.Log("already try logining ANDROID");
		}
		else if (Application.internetReachability == NetworkReachability.NotReachable)
		{
			Debug.LogError("Network Not Reachable");
			_isLogining = false;
			if (m_eventLoginCallback != null)
			{
				m_eventLoginCallback(obj: false);
			}
		}
		else
		{
			_isLogining = true;
			PDSDK_PC.Login(p1);
		}
	}

	public void ResetGuest(string p1)
	{
	}

	public void LoginWithType(string p1, string p2)
	{
		PDSDK_PC.Login(p2);
	}

	public void Logout(string p1)
	{
		PDSDK_PC.Logout(p1);
	}

	public void StartGame(string p1)
	{
		PDSDK_PC.StartGame(p1);
	}

	public void GetProductsList()
	{
		PDSDK_PC.GetProductsList();
	}

	public void restorePayment()
	{
	}

	public void DoPay(string p1, int p2, string p3, string p4, double p5, string p6, string p7)
	{
		PDSDK_PC.DoPay(p1, p2, p3, p4, p5, p6, p7);
	}

	public void DoPayWithLimit(int p1, string p2, int p3, string p4, string p5, double p6, string p7, string p8)
	{
		PDSDK_PC.DoPay(p2, p3, p4, p5, p6, p7, p8);
	}

	public void DoPromotingPay(string p1, int p2, string p3, string p4, double p5, string p6, string p7)
	{
	}

	public void DoPromotingWithLimitPay(int p1, string p2, int p3, string p4, string p5, double p6, string p7, string p8)
	{
	}

	public void doAddLocalPush(string p1, string p2, string p3, string p4, string p5)
	{
	}

	public void doFirstScreen()
	{
	}

	public void SwitchUser()
	{
	}

	public void userCenter()
	{
		Debug.Log("Call userCenter");
		PDSDK_PC.UserCenter();
	}

	public void exit()
	{
		PDSDK_PC.Exit();
	}

	public string GetPustToken()
	{
		return "";
	}

	public void bindPushAccount(string p1)
	{
	}

	public string GetDeviceID()
	{
		return PDSDK_PC.GetDeviceID();
	}

	public int GetBattery()
	{
		return 0;
	}

	public void WebInvestigation()
	{
		PDSDK_PC.WebInvestigation();
	}

	public void OpenInvestigation(int p1 = 1)
	{
		Debug.Log("PDSDK.OpenInvestigation()");
		callWebView(string.Empty, 1, 0, "enq", "{\"tag\": \"100" + p1 + "\"}");
	}

	public void PathOrder()
	{
	}

	public void ShowPayHelp()
	{
	}

	public void printGameEventLog(string p1, string p2)
	{
		PDSDK_PC.PrintGameEventLog(p1, p2);
	}

	public string doSetExtData(string p1, string p2)
	{
		PDSDK_PC.DoSetExtData(p1, p2);
		return "";
	}

	public string getChannelID()
	{
		return PDSDK_PC.getCommonProperty("channel_id");
	}

	public void doSaveImageToPhotoLibrary(string p1)
	{
		PDSDK_PC.SaveImageToPhotoLibrary(p1);
	}

	public void doQQVIP()
	{
	}

	public void callWebView(string p1, int p2, int p3, string p4, string p5)
	{
		PDSDK_PC.CallWebView(p1, p2, p3, p4, p5);
	}

	public void clearLocalNotifications()
	{
	}

	public void callCustomerServiceWeb()
	{
		Debug.Log("callCustomerServiceWeb");
		PDSDK_PC.callCustomerServiceWeb();
	}

	public void callCustomerService()
	{
	}

	public void doshare(string p1)
	{
	}

	public void doGetImagePath(int p1, int p2)
	{
	}

	public string UserLoginType()
	{
		string text = "";
		Debug.Log("pdsdk UserLoginType: " + text);
		return text;
	}

	public void doUnBind()
	{
	}

	public void doBindGuest(string p1)
	{
	}

	public void setSDKLangue(string p1)
	{
		Debug.Log("setSDKLangue " + p1);
		PDSDK_PC.SetSDKLanguage(p1, onLangueChangeSuccess);
	}

	public string getSysCountry()
	{
		string text = "";
		text = PDSDK_PC.GetSysCountry();
		Debug.Log("getSysCountry " + text);
		return text;
	}

	public string getSysLangue()
	{
		string text = "";
		text = PDSDK_PC.GetSysLangue();
		Debug.Log("getSysLangue " + text);
		return text;
	}

	public void doOpenFBFanPage()
	{
		PDSDK_PC.DoOpenFBFanPage();
	}

	public string getECID()
	{
		return PDSDK_PC.GetECID();
	}

	public bool isEuCountry()
	{
		bool flag = false;
		return PDSDK_PC.IsEuCountry();
	}

	public void payGiftCard(string p1, string p2)
	{
	}

	public bool requestPermission(string p1, string p2)
	{
		return false;
	}

	public bool checkPermission(string p1, string p2)
	{
		return false;
	}

	public void singleFileDownload(string p1, ref int p2)
	{
		p2 = -1;
		Debug.Log("singleFileDownload:" + p1);
	}

	public void noticeCenterState(int p1, string p2)
	{
		PDSDK_PC.NoticeCenterState(p1, p2);
	}

	public void doStartRecord()
	{
	}

	public void doStopRecord()
	{
	}

	public void doBoradcast()
	{
	}

	public void doOpenRequestReview()
	{
	}

	public void doStartQRLogin(string p1)
	{
	}

	public void doOpenCertification()
	{
	}

	public int checkSystemPushFlag()
	{
		return 1;
	}

	public void openAppSetting()
	{
	}

	public int getHorizontalOffset()
	{
		return 0;
	}

	public int getVerticalOffset()
	{
		return 0;
	}

	public int getSignalStrength()
	{
		return 4;
	}

	public void doOpenURI(string p1)
	{
	}

	public void onCheckGiftCardItemInfoSuccess(string p1)
	{
		Debug.Log("onCheckGiftCardItemInfoSuccess " + p1);
		JsonData jsonData = JsonMapper.ToObject(p1);
		string arg = (string)jsonData["message"];
		string arg2 = (string)jsonData["data"];
		showAndroidToast("onCheckGiftCardItemInfoSuccess " + p1);
		if (EventOnCheckGiftCardItemInfoSuccess != null)
		{
			EventOnCheckGiftCardItemInfoSuccess(arg, arg2);
		}
	}

	public void onPayGiftCardSuccess(string p1)
	{
		Debug.Log("onPayGiftCardSuccess " + p1);
		JsonData jsonData = JsonMapper.ToObject(p1);
		_ = (string)jsonData["message"];
		_ = (string)jsonData["data"];
		showAndroidToast("onPayGiftCardSuccess " + p1);
	}

	public void onPayGiftCardFailed(string p1)
	{
		Debug.Log("onPayGiftCardFailed " + p1);
		JsonData jsonData = JsonMapper.ToObject(p1);
		_ = (string)jsonData["message"];
		_ = (string)jsonData["data"];
		showAndroidToast("onPayGiftCardFailed " + p1);
	}

	public void onLoginSuccess(string p1)
	{
		Debug.Log("onLoginSuccess " + p1);
		isLogin = true;
		InitLoginResult(p1);
		showAndroidToast("login success" + p1);
		if (isDebug && isVerfy)
		{
			verifyToken(p1);
		}
		_isLogining = false;
		isLogin = true;
		if (m_eventLoginCallback != null)
		{
			m_eventLoginCallback(obj: true);
		}
	}

	public void onLoginFailed(string p1)
	{
		Debug.Log("onLoginFailed " + p1);
		JsonData jsonData = JsonMapper.ToObject(p1);
		string text = (string)jsonData["message"];
		string item = (string)jsonData["customparams"];
		showAndroidToast("login failed" + text);
		m_LoginResult.Clear();
		m_LoginResult.Add(text);
		m_LoginResult.Add(item);
		_isLogining = false;
		if (m_eventLoginCallback != null)
		{
			m_eventLoginCallback(obj: false);
		}
	}

	public void onLoginCancel(string p1)
	{
		Debug.Log("onLoginCancel " + p1);
		JsonData jsonData = JsonMapper.ToObject(p1);
		_ = (string)jsonData["message"];
		_ = (string)jsonData["customparams"];
		if (m_eventLoginCallback != null)
		{
			m_eventLoginCallback(obj: false);
		}
		_isLogining = false;
	}

	public void onLogoutSuccess(string p1)
	{
		Debug.Log("onLogoutSuccess " + p1);
		isLogin = false;
		_ = (string)JsonMapper.ToObject(p1)["customparams"];
		showAndroidToast("logout success");
		if (m_eventLogoutCallback != null)
		{
			m_eventLogoutCallback(obj: true);
		}
	}

	public void onLogoutFailed(string p1)
	{
		Debug.Log("onLogoutFailed " + p1);
		JsonData jsonData = JsonMapper.ToObject(p1);
		string text = (string)jsonData["message"];
		_ = (string)jsonData["customparams"];
		showAndroidToast("logout failed" + text);
		if (m_eventLogoutCallback != null)
		{
			m_eventLogoutCallback(obj: false);
		}
	}

	public void onLogoutCancel(string p1)
	{
		Debug.Log("onLogoutCancel " + p1);
		JsonData jsonData = JsonMapper.ToObject(p1);
		string text = (string)jsonData["message"];
		_ = (string)jsonData["customparams"];
		showAndroidToast("logout cancel" + text);
	}

	public void onGetProductsListSuccess(string p1)
	{
		Debug.Log("onGetProductsListSuccess " + p1);
		goodlistjson = JsonMapper.ToObject(JsonMapper.ToObject(p1)["data"].ToString());
		showAndroidToast("GetProductsList success " + p1);
		if (m_eventOnGetProductsList != null)
		{
			m_eventOnGetProductsList(obj: true);
		}
	}

	public void onGetProductsListFailed(string p1)
	{
		Debug.Log("onGetProductsListFailed " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("GetProductsList failed " + p1);
		if (m_eventOnGetProductsList != null)
		{
			m_eventOnGetProductsList(obj: false);
		}
	}

	public void onPaySuccess(string p1)
	{
		Debug.Log("onPaySuccess " + p1);
		JsonMapper.ToObject(p1);
		showAndroidToast("onPaySuccess success " + p1);
		if (m_eventOnPayCallback != null)
		{
			m_eventOnPayCallback(obj: true);
		}
	}

	public void onPayFailed(string p1)
	{
		Debug.Log("onPayFailed " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onPayFailed " + p1);
		if (m_eventOnPayCallback != null)
		{
			m_eventOnPayCallback(obj: false);
		}
	}

	public void onPayCancel(string p1)
	{
		Debug.Log("onPayCancel " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onPayCancel " + p1);
		if (m_eventOnPayCancel != null)
		{
			m_eventOnPayCancel();
		}
	}

	public void onSDKPromotingPaySuccess(string p1)
	{
		Debug.Log("PDSDK.onSDKPromotingPaySuccess " + p1);
		JsonData jsonData = JsonMapper.ToObject(p1);
		m_promotingPayGoodsRegisterId = (string)jsonData["goodsRegisterID"];
		if (m_eventOnSDKPromotingPaySuccess != null)
		{
			m_eventOnSDKPromotingPaySuccess(m_promotingPayGoodsRegisterId);
		}
		showAndroidToast("onSDKPromotingPaySuccess success " + p1);
	}

	public void onSDKPromotingPayFailed(string p1)
	{
		Debug.Log("PDSDK.onSDKPromotingPayFailed " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onSDKPromotingPayFailed " + p1);
	}

	public void onSDKPromotingPayCancel(string p1)
	{
		Debug.Log("PDSDK.onSDKPromotingPayCancel " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onSDKPromotingPayCancel " + p1);
	}

	public void onGetPayHistorySuccess(string p1)
	{
		Debug.Log("onGetPayHistorySuccess " + p1);
		JsonMapper.ToObject(p1);
		showAndroidToast("GetPayHistory success " + p1);
	}

	public void onGetPayHistoryFailed(string p1)
	{
		Debug.Log("onGetPayHistoryFailed " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("GetPayHistory failed " + p1);
	}

	public void OnHarmonyBackPressed(string p1)
	{
		Debug.Log("OnHarmonyBackPressed " + p1);
	}

	public void onInitSuccess(string p1)
	{
		Debug.Log("onInitSuccess " + p1);
		if (!string.IsNullOrEmpty(p1))
		{
			JsonData jsonData = JsonMapper.ToObject(p1);
			if (((IDictionary)jsonData).Contains((object)"isReview"))
			{
				SDKHelper.IsIosReview = jsonData["isReview"].ToString() == "1";
			}
		}
		_isInit = true;
		if (m_eventInitCallback != null)
		{
			m_eventInitCallback(obj: true);
		}
	}

	public void onInitFailed(string p1)
	{
		Debug.Log("onInitFailed " + p1);
		showAndroidToast("Init failed " + p1);
		_isInit = false;
		if (m_eventInitCallback != null)
		{
			m_eventInitCallback(obj: false);
		}
	}

	public void onForceUpdate(string p1)
	{
		Debug.Log("onForceUpdate " + p1);
		if (EventOnForceUpdate != null)
		{
			EventOnForceUpdate();
		}
	}

	public void onswitchUserSuccess(string p1)
	{
		Debug.Log("onswitchUserSuccess " + p1);
		showAndroidToast("switchUser Success " + p1);
		InitLoginResult(p1);
		if (eventSwitchUserSuccessCallback != null)
		{
			eventSwitchUserSuccessCallback(obj: true);
		}
	}

	public void onswitchUserFailed(string p1)
	{
		Debug.Log("onswitchUserFailed " + p1);
		showAndroidToast("switchUser Failed " + p1);
		if (eventSwitchUserSuccessCallback != null)
		{
			eventSwitchUserSuccessCallback(obj: false);
		}
	}

	public void onswitchUserCancel(string p1)
	{
		Debug.Log("onswitchUserCancel " + p1);
		showAndroidToast("switchUser Cancel " + p1);
		if (eventSwitchUserSuccessCallback != null)
		{
			eventSwitchUserSuccessCallback(obj: false);
		}
	}

	public void onVerifyTokenSuccess(string p1)
	{
		Debug.Log("onVerifyTokenSuccess " + p1);
		showAndroidToast("VerifyToken Success " + p1);
	}

	public void onVerifyTokenFailed(string p1)
	{
		Debug.Log("onVerifyTokenFailed " + p1);
		showAndroidToast("VerifyToken Failed " + p1);
	}

	public void onDoSetExtDataSuccess(string p1)
	{
		Debug.Log("onDoSetExtDataSuccess " + p1);
		JsonData jsonData = JsonMapper.ToObject(p1);
		string text = (string)jsonData["data"];
		string text2 = (string)jsonData["message"];
		string text3 = (string)jsonData["type"];
		showAndroidToast("[onDoSetExtDataSuccess] message ：" + text2 + " data :" + text + " type ：" + text3);
	}

	public void onDoSetExtDataFailed(string p1)
	{
		Debug.Log("onDoSetExtDataFailed " + p1);
		JsonData jsonData = JsonMapper.ToObject(p1);
		string text = (string)jsonData["data"];
		string text2 = (string)jsonData["message"];
		string text3 = (string)jsonData["type"];
		showAndroidToast("[onDoSetExtDataFailed] message ：" + text2 + " data :" + text + " type ：" + text3);
	}

	public void onExitSuccess(string p1)
	{
		Debug.Log("onExitSuccess " + p1);
		JsonData jsonData = JsonMapper.ToObject(p1);
		_ = (string)jsonData["data"];
		_ = (string)jsonData["message"];
		showAndroidToast("onDoSetExtDataFailed " + p1);
		_isExitSuccess = true;
	}

	public void onExitFailed(string p1)
	{
		Debug.Log("onExitFailed " + p1);
		JsonData jsonData = JsonMapper.ToObject(p1);
		_ = (string)jsonData["data"];
		_ = (string)jsonData["message"];
		showAndroidToast("onExitFailed " + p1);
		_isExitSuccess = false;
	}

	public void onMemoryWarning(string p1)
	{
		Debug.Log("onMemoryWarning " + p1);
		stringToEdit = stringToEdit + " onMemoryWarning  callback is " + p1 + "\n";
		if (m_eventOnMemoryWarning != null)
		{
			m_eventOnMemoryWarning();
		}
	}

	public void onShareSuccess(string p1)
	{
		Debug.Log("onShareSuccess " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onShareSuccess" + p1);
		Debug.Log("onShareSuccess:" + p1);
		if (EventOnDoShareCallBack != null)
		{
			EventOnDoShareCallBack(obj: true);
		}
	}

	public void onShareFailed(string p1)
	{
		Debug.Log("onShareFailed " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onShareFailed" + p1);
		Debug.Log("onShareFailed:" + p1);
		if (EventOnDoShareCallBack != null)
		{
			EventOnDoShareCallBack(obj: false);
		}
	}

	public void onShareCancel(string p1)
	{
		Debug.Log("onShareCancel " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onShareCancel" + p1);
		Debug.Log("onShareCancel:" + p1);
		if (EventOnDoShareCancel != null)
		{
			EventOnDoShareCancel();
		}
	}

	private void onGetImagePathFailed(string p1)
	{
		Debug.Log("onGetImagePathFailed " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onGetImagePathFailed" + p1);
	}

	private void onGetImagePathSuccess(string p1)
	{
		Debug.Log("onGetImagePathSuccess " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onGetImagePathSuccess" + p1);
	}

	public void onRecordStartSuccess(string p1)
	{
		Debug.Log("onRecordStartSuccess " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onShareCancel" + p1);
	}

	public void onRecordStartFail(string p1)
	{
		Debug.Log("onRecordStartFail " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onShareCancel" + p1);
	}

	public void onRecordStopSuccess(string p1)
	{
		Debug.Log("onRecordStopSuccess " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onShareCancel" + p1);
	}

	public void onRecordStopFail(string p1)
	{
		Debug.Log("onRecordStopFail " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onShareCancel" + p1);
	}

	public void onBoradcastSuccess(string p1)
	{
		Debug.Log("onBoradcastSuccess " + p1);
		showAndroidToast("onShareCancel" + p1);
	}

	public void onBoradcastFail(string p1)
	{
		Debug.Log("onBoradcastFail " + p1);
		showAndroidToast("onShareCancel" + p1);
	}

	public void onDoQuestionSuccess(string p1)
	{
		Debug.Log("onDoQuestionSuccess " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onDoQuestionSuccess" + p1);
	}

	public void onDoQuestionFailed(string p1)
	{
		Debug.Log("onDoQuestionFailed " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onDoQuestionFailed" + p1);
	}

	public void oncallWebViewSuccess(string p1)
	{
		Debug.Log("oncallWebViewSuccess " + p1);
		JsonData jsonData = JsonMapper.ToObject(p1);
		_ = (string)jsonData["message"];
		showAndroidToast("oncallWebViewSuccess" + p1);
		try
		{
			JsonData jsonData2 = JsonMapper.ToObject(jsonData["data"].ToString());
			if ((string)jsonData2["action"] == "enq")
			{
				if (m_eventDoQuestionSucceed != null)
				{
					m_eventDoQuestionSucceed();
				}
			}
			else if ((string)jsonData2["action"] == "subscription")
			{
				if (m_eventOnAllowBuySubscription != null)
				{
					m_eventOnAllowBuySubscription();
				}
			}
			else if ((string)jsonData2["action"] == "userInfo")
			{
				if (m_eventDoWebActionSucceed != null)
				{
					m_eventDoWebActionSucceed("userInfo");
				}
			}
			else if ((string)jsonData2["action"] == "activity")
			{
				if (m_eventDoWebActionSucceed != null)
				{
					m_eventDoWebActionSucceed("activity");
				}
			}
			else if ((string)jsonData2["action"] == "faq" && m_eventDoWebFaqCB != null)
			{
				m_eventDoWebFaqCB(obj: true);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("PDSDK.oncallWebViewSuccess - Exception: " + ex.ToString());
		}
	}

	public void oncallWebViewFailed(string p1)
	{
		Debug.Log("oncallWebViewFailed " + p1);
		JsonData jsonData = JsonMapper.ToObject(p1);
		_ = (string)jsonData["message"];
		showAndroidToast("oncallWebViewFailed" + p1);
		try
		{
			JsonData jsonData2 = JsonMapper.ToObject(jsonData["data"].ToString());
			if ((string)jsonData2["action"] == "enq")
			{
				if (m_eventDoQuestionFailed != null)
				{
					m_eventDoQuestionFailed();
				}
			}
			else if ((string)jsonData2["action"] == "userInfo")
			{
				if (m_eventDoWebActionFailed != null)
				{
					m_eventDoWebActionFailed("userInfo");
				}
			}
			else if ((string)jsonData2["action"] == "activity")
			{
				if (m_eventDoWebActionFailed != null)
				{
					m_eventDoWebActionFailed("activity");
				}
			}
			else if ((string)jsonData2["action"] == "faq" && m_eventDoWebFaqCB != null)
			{
				m_eventDoWebFaqCB(obj: false);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("PDSDK.oncallWebViewFailed - Exception: " + ex.ToString());
		}
	}

	public void oncallWebViewCancel(string p1)
	{
		Debug.Log("oncallWebViewCancel " + p1);
		JsonData jsonData = JsonMapper.ToObject(p1);
		_ = (string)jsonData["message"];
		showAndroidToast("oncallWebViewCancel" + p1);
		try
		{
			JsonData jsonData2 = JsonMapper.ToObject(jsonData["data"].ToString());
			if ((string)jsonData2["action"] == "enq")
			{
				if (m_eventDoQuestionFailed != null)
				{
					m_eventDoQuestionFailed();
				}
			}
			else if ((string)jsonData2["action"] == "userInfo")
			{
				if (m_eventDoWebActionFailed != null)
				{
					m_eventDoWebActionFailed("userInfo");
				}
			}
			else if ((string)jsonData2["action"] == "activity")
			{
				if (m_eventDoWebActionFailed != null)
				{
					m_eventDoWebActionFailed("activity");
				}
			}
			else if ((string)jsonData2["action"] == "faq" && m_eventDoWebFaqCB != null)
			{
				m_eventDoWebFaqCB(obj: false);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("PDSDK.oncallWebViewFailed - Exception: " + ex.ToString());
		}
	}

	public void onWebViewOpen()
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.SDK_WEBVIEW, p2: true);
		Debug.Log("onWebViewOpen ");
	}

	public void onWebViewClose()
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.SDK_WEBVIEW, p2: false);
		Debug.Log("onWebViewClose ");
	}

	private void onQRLoginSuccess(string p1)
	{
		Debug.Log("onQRLoginSuccess " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onQRLoginSuccess" + p1);
		if (EventOnQRLoginCallBack != null)
		{
			EventOnQRLoginCallBack(obj: true);
		}
	}

	private void onQRLoginFailed(string p1)
	{
		Debug.Log("onQRLoginFailed " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onQRLoginFailed" + p1);
		if (EventOnQRLoginCallBack != null)
		{
			EventOnQRLoginCallBack(obj: false);
		}
	}

	private void onQRLoginCancel(string p1)
	{
		Debug.Log("onQRLoginCancel " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onQRLoginCancel" + p1);
		if (EventOnQRLoginCallBack != null)
		{
			EventOnQRLoginCallBack(obj: false);
		}
	}

	public void onDoSaveImageToPhotoLibrarySuccess(string p1)
	{
		Debug.Log("onDoSaveImageToPhotoLibrarySuccess " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onDoSaveImageToPhotoLibrarySuccess" + p1);
		if (EventOnSaveImageRet != null)
		{
			EventOnSaveImageRet(obj: true);
		}
	}

	public void onDoSaveImageToPhotoLibraryFailed(string p1)
	{
		Debug.Log("onDoSaveImageToPhotoLibraryFailed " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onDoSaveImageToPhotoLibraryFailed" + p1);
		if (EventOnSaveImageRet != null)
		{
			EventOnSaveImageRet(obj: false);
		}
	}

	private void onBindGuestSuccess(string p1)
	{
		Debug.Log("onBindGuestSuccess " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onBindGuestSuccess" + p1);
		if (EventOnBindGuestEnd != null)
		{
			EventOnBindGuestEnd();
		}
	}

	private void onBindGuestFailed(string p1)
	{
		Debug.Log("onBindGuestFailed " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onBindGuestFailed" + p1);
		if (EventOnBindGuestEnd != null)
		{
			EventOnBindGuestEnd();
		}
	}

	private void onBindGuestCancel(string p1)
	{
		Debug.Log("onBindGuestCancel " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onBindGuestCancel" + p1);
		if (EventOnBindGuestEnd != null)
		{
			EventOnBindGuestEnd();
		}
	}

	private void onLangueChangeSuccess(string p1)
	{
		Debug.Log("onLangueChangeSuccess" + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onLangueChangeSuccess" + p1);
	}

	private void onLangueChangeFailed(string p1)
	{
		Debug.Log("onLangueChangeFailed " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onLangueChangeFailed" + p1);
	}

	private void onUnBindSuccess(string p1)
	{
		Debug.Log("onUnBindSuccess " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onUnBindSuccess" + p1);
	}

	private void onUnBindFailed(string p1)
	{
		Debug.Log("onUnBindFailed " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onUnBindFailed" + p1);
	}

	private void onUnBindCancel(string p1)
	{
		Debug.Log("onUnBindCancel " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onUnBindCancel" + p1);
	}

	private void onRequestPermissionSuccess(string p1)
	{
		Debug.Log("onRequestPermissionSuccess " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onRequestPermissionSuccess" + p1);
	}

	private void onRequestPermissionFailed(string p1)
	{
		Debug.Log("onRequestPermissionFailed " + p1);
		_ = (string)JsonMapper.ToObject(p1)["message"];
		showAndroidToast("onRequestPermissionFailed" + p1);
	}

	public void onNoticeCenterStateSuccess(string p1)
	{
		Debug.Log("onNoticeCenterStateSuccess " + p1);
		try
		{
			string text = JsonMapper.ToObject(p1)["data"].ToString();
			JsonData jsonData = JsonMapper.ToObject(text);
			JsonData jsonData2 = jsonData["redInfo"];
			double value = double.Parse(jsonData["polling"].ToString());
			if (((IDictionary)jsonData2).Contains((object)"root_info"))
			{
				noticeCenterStateInfoDic.set_Item("root_info", jsonData2["root_info"]);
				nextNoticeCenterStateTimeDic.set_Item("root_info", DateTime.Now.AddSeconds(value));
			}
			if (EventOnNoticeCenterStateSuccess != null)
			{
				EventOnNoticeCenterStateSuccess(text);
			}
		}
		catch (Exception)
		{
			Debug.LogError("onNoticeCenterStateSuccess 解析失败 :" + p1);
		}
	}

	public void onNoticeCenterStateFailed(string p1)
	{
		Debug.Log("onNoticeCenterStateFailed " + p1);
		JsonData jsonData = JsonMapper.ToObject(p1);
		string obj = (string)jsonData["data"];
		_ = (string)jsonData["message"];
		_ = (string)jsonData["notice_id"];
		if (EventOnNoticeCenterStateFailed != null)
		{
			EventOnNoticeCenterStateFailed(obj);
		}
	}

	private void onSingalFileDownloadSuccess(string p1)
	{
		Debug.Log("onSingalFileDownloadSuccess " + p1);
		JsonData jsonData = JsonMapper.ToObject(p1);
		_ = (string)jsonData["message"];
		string text = (string)jsonData["data"];
		showAndroidToast("onSingalFileDownloadSuccess" + text);
		if (EventSingleFileDownloadSuccess != null)
		{
			Debug.Log("onSingalFileDownloadSuccessCallEvt");
			try
			{
				JsonData jsonData2 = JsonMapper.ToObject(text);
				string arg = (string)jsonData2["filename"];
				int arg2 = (int)jsonData2["ret"];
				EventSingleFileDownloadSuccess(arg, arg2);
			}
			catch (Exception)
			{
				Debug.LogError("onSingalFileDownloadSuccess 解析失败 :" + p1);
			}
		}
	}

	private void onConfigurationChangedWindows(string p1)
	{
		Debug.Log("onConfigurationChangedWindows " + p1);
		JsonData jsonData = JsonMapper.ToObject(p1);
		int p2 = (int)jsonData["width"];
		int p3 = (int)jsonData["heigh"];
		showAndroidToast("onConfigurationChangedWindows success:" + p2 + "*" + p3);
		Singleton<QualityManager>.Instance._0024HPb(p2, p3, p3: true);
	}

	public static string GetLastErrorMsg()
	{
		return msLastErrorMsg;
	}

	public void showAndroidToast(string p1)
	{
		msLastErrorMsg = p1;
	}

	public void verifyToken(string p1)
	{
	}

	private IEnumerator Perform(IEnumerator p1, Action p2 = null)
	{
		p2 = p2 ?? ((Action)(() =>
		{
		}));
		yield return StartCoroutine(p1);
		p2();
	}

	public static void DoCoroutine(IEnumerator p1, Action p2 = null)
	{
		_instance.StartCoroutine(_instance.Perform(p1, p2));
	}

	public string MakeRoleExchangeCode(string p1, string p2, string p3, string p4)
	{
		string text = "#" + p1 + "#" + p2 + "#" + p3 + "#" + p4 + "#";
		string text2 = ToCRC16(text + "MakeRoleExchangeCode");
		return text + text2;
	}

	public string ToCRC16(string p1)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(p1);
		byte[] array = CRC16(bytes);
		StringBuilder stringBuilder = new StringBuilder(4);
		stringBuilder.Append(Convert.ToString(array[0], 16).PadLeft(2, '0'));
		stringBuilder.Append(Convert.ToString(array[1], 16).PadLeft(2, '0'));
		return stringBuilder.ToString().ToUpper();
	}

	public byte[] CRC16(byte[] p1)
	{
		int num = p1.Length;
		if (num > 0)
		{
			ushort num2 = ushort.MaxValue;
			for (int i = 0; i < num; i++)
			{
				num2 ^= p1[i];
				for (int j = 0; j < 8; j++)
				{
					num2 = (((num2 & 1) == 0) ? ((ushort)(num2 >> 1)) : ((ushort)((num2 >> 1) ^ 0xA001)));
				}
			}
			byte b = (byte)((num2 & 0xFF00) >> 8);
			byte b2 = (byte)(num2 & 0xFF);
			return new byte[2] { b, b2 };
		}
		return new byte[2];
	}

	private void InitLoginResult(string p1)
	{
		JsonData jsonData = JsonMapper.ToObject(p1);
		string item = (string)jsonData["data"];
		string item2 = (string)jsonData["opcode"];
		string item3 = (string)jsonData["channel_id"];
		string item4 = (string)jsonData["customparams"];
		m_LoginResult.Clear();
		m_LoginResult.Add(item);
		m_LoginResult.Add(item2);
		m_LoginResult.Add(item3);
		m_LoginResult.Add(item4);
		if (((IDictionary)jsonData).Contains((object)"operators"))
		{
			string item5 = (string)jsonData["operators"];
			m_LoginResult.Add(item5);
		}
		m_loginType = SdkLoginType.ZiLongGame;
		Debug.Log("m_LoginResult.Add data=" + m_LoginResult.get_Item(0) + "-");
		Debug.Log("m_LoginResult.Add opcode=" + m_LoginResult.get_Item(1) + "-");
		Debug.Log("m_LoginResult.Add channel_id=" + m_LoginResult.get_Item(2) + "-");
		Debug.Log("m_LoginResult.Add customparams=" + m_LoginResult.get_Item(3) + "-");
		if (m_LoginResult.Count >= 5)
		{
			Debug.Log("m_LoginResult.Add operators=" + m_LoginResult.get_Item(4) + "-");
		}
	}
}
