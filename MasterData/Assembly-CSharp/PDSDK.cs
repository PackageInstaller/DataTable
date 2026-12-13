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

	public struct LoginSuccessMsg(string _1, string _1, string _1, string _1)
	{
		public string data = _1;

		public string opcode = _1;

		public string channel_id = _1;

		public string customparams = _1;

		public static LoginSuccessMsg Parse(string _1)
		{
			JsonData jsonData = JsonMapper.ToObject(_1);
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

	public void Login(string _1)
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
			PDSDK_PC.Login(_1);
		}
	}

	public void ResetGuest(string _1)
	{
	}

	public void LoginWithType(string _1, string _1)
	{
		PDSDK_PC.Login(_1);
	}

	public void Logout(string _1)
	{
		PDSDK_PC.Logout(_1);
	}

	public void StartGame(string _1)
	{
		PDSDK_PC.StartGame(_1);
	}

	public void GetProductsList()
	{
		PDSDK_PC.GetProductsList();
	}

	public void restorePayment()
	{
	}

	public void DoPay(string _1, int _1, string _1, string _1, double _1, string _1, string _1)
	{
		PDSDK_PC.DoPay(_1, _1, _1, _1, _1, _1, _1);
	}

	public void DoPayWithLimit(int _1, string _1, int _1, string _1, string _1, double _1, string _1, string _1)
	{
		PDSDK_PC.DoPay(_1, _1, _1, _1, _1, _1, _1);
	}

	public void DoPromotingPay(string _1, int _1, string _1, string _1, double _1, string _1, string _1)
	{
	}

	public void DoPromotingWithLimitPay(int _1, string _1, int _1, string _1, string _1, double _1, string _1, string _1)
	{
	}

	public void doAddLocalPush(string _1, string _1, string _1, string _1, string _1)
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

	public void bindPushAccount(string _1)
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

	public void OpenInvestigation(int _1 = 1)
	{
		Debug.Log("PDSDK.OpenInvestigation()");
		callWebView(string.Empty, 1, 0, "enq", "{\"tag\": \"100" + _1 + "\"}");
	}

	public void PathOrder()
	{
	}

	public void ShowPayHelp()
	{
	}

	public void printGameEventLog(string _1, string _1)
	{
		PDSDK_PC.PrintGameEventLog(_1, _1);
	}

	public string doSetExtData(string _1, string _1)
	{
		PDSDK_PC.DoSetExtData(_1, _1);
		return "";
	}

	public string getChannelID()
	{
		return PDSDK_PC.getCommonProperty("channel_id");
	}

	public void doSaveImageToPhotoLibrary(string _1)
	{
		PDSDK_PC.SaveImageToPhotoLibrary(_1);
	}

	public void doQQVIP()
	{
	}

	public void callWebView(string _1, int _1, int _1, string _1, string _1)
	{
		PDSDK_PC.CallWebView(_1, _1, _1, _1, _1);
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

	public void doshare(string _1)
	{
	}

	public void doGetImagePath(int _1, int _1)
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

	public void doBindGuest(string _1)
	{
	}

	public void setSDKLangue(string _1)
	{
		Debug.Log("setSDKLangue " + _1);
		PDSDK_PC.SetSDKLanguage(_1, onLangueChangeSuccess);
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

	public void payGiftCard(string _1, string _1)
	{
	}

	public bool requestPermission(string _1, string _1)
	{
		return false;
	}

	public bool checkPermission(string _1, string _1)
	{
		return false;
	}

	public void singleFileDownload(string _1, ref int _1)
	{
		_1 = -1;
		Debug.Log("singleFileDownload:" + _1);
	}

	public void noticeCenterState(int _1, string _1)
	{
		PDSDK_PC.NoticeCenterState(_1, _1);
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

	public void doStartQRLogin(string _1)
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

	public void doOpenURI(string _1)
	{
	}

	public void onCheckGiftCardItemInfoSuccess(string _1)
	{
		Debug.Log("onCheckGiftCardItemInfoSuccess " + _1);
		JsonData jsonData = JsonMapper.ToObject(_1);
		string arg = (string)jsonData["message"];
		string arg2 = (string)jsonData["data"];
		showAndroidToast("onCheckGiftCardItemInfoSuccess " + _1);
		if (EventOnCheckGiftCardItemInfoSuccess != null)
		{
			EventOnCheckGiftCardItemInfoSuccess(arg, arg2);
		}
	}

	public void onPayGiftCardSuccess(string _1)
	{
		Debug.Log("onPayGiftCardSuccess " + _1);
		JsonData jsonData = JsonMapper.ToObject(_1);
		_ = (string)jsonData["message"];
		_ = (string)jsonData["data"];
		showAndroidToast("onPayGiftCardSuccess " + _1);
	}

	public void onPayGiftCardFailed(string _1)
	{
		Debug.Log("onPayGiftCardFailed " + _1);
		JsonData jsonData = JsonMapper.ToObject(_1);
		_ = (string)jsonData["message"];
		_ = (string)jsonData["data"];
		showAndroidToast("onPayGiftCardFailed " + _1);
	}

	public void onLoginSuccess(string _1)
	{
		Debug.Log("onLoginSuccess " + _1);
		isLogin = true;
		InitLoginResult(_1);
		showAndroidToast("login success" + _1);
		if (isDebug && isVerfy)
		{
			verifyToken(_1);
		}
		_isLogining = false;
		isLogin = true;
		if (m_eventLoginCallback != null)
		{
			m_eventLoginCallback(obj: true);
		}
	}

	public void onLoginFailed(string _1)
	{
		Debug.Log("onLoginFailed " + _1);
		JsonData jsonData = JsonMapper.ToObject(_1);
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

	public void onLoginCancel(string _1)
	{
		Debug.Log("onLoginCancel " + _1);
		JsonData jsonData = JsonMapper.ToObject(_1);
		_ = (string)jsonData["message"];
		_ = (string)jsonData["customparams"];
		if (m_eventLoginCallback != null)
		{
			m_eventLoginCallback(obj: false);
		}
		_isLogining = false;
	}

	public void onLogoutSuccess(string _1)
	{
		Debug.Log("onLogoutSuccess " + _1);
		isLogin = false;
		_ = (string)JsonMapper.ToObject(_1)["customparams"];
		showAndroidToast("logout success");
		if (m_eventLogoutCallback != null)
		{
			m_eventLogoutCallback(obj: true);
		}
	}

	public void onLogoutFailed(string _1)
	{
		Debug.Log("onLogoutFailed " + _1);
		JsonData jsonData = JsonMapper.ToObject(_1);
		string text = (string)jsonData["message"];
		_ = (string)jsonData["customparams"];
		showAndroidToast("logout failed" + text);
		if (m_eventLogoutCallback != null)
		{
			m_eventLogoutCallback(obj: false);
		}
	}

	public void onLogoutCancel(string _1)
	{
		Debug.Log("onLogoutCancel " + _1);
		JsonData jsonData = JsonMapper.ToObject(_1);
		string text = (string)jsonData["message"];
		_ = (string)jsonData["customparams"];
		showAndroidToast("logout cancel" + text);
	}

	public void onGetProductsListSuccess(string _1)
	{
		Debug.Log("onGetProductsListSuccess " + _1);
		goodlistjson = JsonMapper.ToObject(JsonMapper.ToObject(_1)["data"].ToString());
		showAndroidToast("GetProductsList success " + _1);
		if (m_eventOnGetProductsList != null)
		{
			m_eventOnGetProductsList(obj: true);
		}
	}

	public void onGetProductsListFailed(string _1)
	{
		Debug.Log("onGetProductsListFailed " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("GetProductsList failed " + _1);
		if (m_eventOnGetProductsList != null)
		{
			m_eventOnGetProductsList(obj: false);
		}
	}

	public void onPaySuccess(string _1)
	{
		Debug.Log("onPaySuccess " + _1);
		JsonMapper.ToObject(_1);
		showAndroidToast("onPaySuccess success " + _1);
		if (m_eventOnPayCallback != null)
		{
			m_eventOnPayCallback(obj: true);
		}
	}

	public void onPayFailed(string _1)
	{
		Debug.Log("onPayFailed " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onPayFailed " + _1);
		if (m_eventOnPayCallback != null)
		{
			m_eventOnPayCallback(obj: false);
		}
	}

	public void onPayCancel(string _1)
	{
		Debug.Log("onPayCancel " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onPayCancel " + _1);
		if (m_eventOnPayCancel != null)
		{
			m_eventOnPayCancel();
		}
	}

	public void onSDKPromotingPaySuccess(string _1)
	{
		Debug.Log("PDSDK.onSDKPromotingPaySuccess " + _1);
		JsonData jsonData = JsonMapper.ToObject(_1);
		m_promotingPayGoodsRegisterId = (string)jsonData["goodsRegisterID"];
		if (m_eventOnSDKPromotingPaySuccess != null)
		{
			m_eventOnSDKPromotingPaySuccess(m_promotingPayGoodsRegisterId);
		}
		showAndroidToast("onSDKPromotingPaySuccess success " + _1);
	}

	public void onSDKPromotingPayFailed(string _1)
	{
		Debug.Log("PDSDK.onSDKPromotingPayFailed " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onSDKPromotingPayFailed " + _1);
	}

	public void onSDKPromotingPayCancel(string _1)
	{
		Debug.Log("PDSDK.onSDKPromotingPayCancel " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onSDKPromotingPayCancel " + _1);
	}

	public void onGetPayHistorySuccess(string _1)
	{
		Debug.Log("onGetPayHistorySuccess " + _1);
		JsonMapper.ToObject(_1);
		showAndroidToast("GetPayHistory success " + _1);
	}

	public void onGetPayHistoryFailed(string _1)
	{
		Debug.Log("onGetPayHistoryFailed " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("GetPayHistory failed " + _1);
	}

	public void OnHarmonyBackPressed(string _1)
	{
		Debug.Log("OnHarmonyBackPressed " + _1);
	}

	public void onInitSuccess(string _1)
	{
		Debug.Log("onInitSuccess " + _1);
		if (!string.IsNullOrEmpty(_1))
		{
			JsonData jsonData = JsonMapper.ToObject(_1);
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

	public void onInitFailed(string _1)
	{
		Debug.Log("onInitFailed " + _1);
		showAndroidToast("Init failed " + _1);
		_isInit = false;
		if (m_eventInitCallback != null)
		{
			m_eventInitCallback(obj: false);
		}
	}

	public void onForceUpdate(string _1)
	{
		Debug.Log("onForceUpdate " + _1);
		if (EventOnForceUpdate != null)
		{
			EventOnForceUpdate();
		}
	}

	public void onswitchUserSuccess(string _1)
	{
		Debug.Log("onswitchUserSuccess " + _1);
		showAndroidToast("switchUser Success " + _1);
		InitLoginResult(_1);
		if (eventSwitchUserSuccessCallback != null)
		{
			eventSwitchUserSuccessCallback(obj: true);
		}
	}

	public void onswitchUserFailed(string _1)
	{
		Debug.Log("onswitchUserFailed " + _1);
		showAndroidToast("switchUser Failed " + _1);
		if (eventSwitchUserSuccessCallback != null)
		{
			eventSwitchUserSuccessCallback(obj: false);
		}
	}

	public void onswitchUserCancel(string _1)
	{
		Debug.Log("onswitchUserCancel " + _1);
		showAndroidToast("switchUser Cancel " + _1);
		if (eventSwitchUserSuccessCallback != null)
		{
			eventSwitchUserSuccessCallback(obj: false);
		}
	}

	public void onVerifyTokenSuccess(string _1)
	{
		Debug.Log("onVerifyTokenSuccess " + _1);
		showAndroidToast("VerifyToken Success " + _1);
	}

	public void onVerifyTokenFailed(string _1)
	{
		Debug.Log("onVerifyTokenFailed " + _1);
		showAndroidToast("VerifyToken Failed " + _1);
	}

	public void onDoSetExtDataSuccess(string _1)
	{
		Debug.Log("onDoSetExtDataSuccess " + _1);
		JsonData jsonData = JsonMapper.ToObject(_1);
		string text = (string)jsonData["data"];
		string text2 = (string)jsonData["message"];
		string text3 = (string)jsonData["type"];
		showAndroidToast("[onDoSetExtDataSuccess] message ：" + text2 + " data :" + text + " type ：" + text3);
	}

	public void onDoSetExtDataFailed(string _1)
	{
		Debug.Log("onDoSetExtDataFailed " + _1);
		JsonData jsonData = JsonMapper.ToObject(_1);
		string text = (string)jsonData["data"];
		string text2 = (string)jsonData["message"];
		string text3 = (string)jsonData["type"];
		showAndroidToast("[onDoSetExtDataFailed] message ：" + text2 + " data :" + text + " type ：" + text3);
	}

	public void onExitSuccess(string _1)
	{
		Debug.Log("onExitSuccess " + _1);
		JsonData jsonData = JsonMapper.ToObject(_1);
		_ = (string)jsonData["data"];
		_ = (string)jsonData["message"];
		showAndroidToast("onDoSetExtDataFailed " + _1);
		_isExitSuccess = true;
	}

	public void onExitFailed(string _1)
	{
		Debug.Log("onExitFailed " + _1);
		JsonData jsonData = JsonMapper.ToObject(_1);
		_ = (string)jsonData["data"];
		_ = (string)jsonData["message"];
		showAndroidToast("onExitFailed " + _1);
		_isExitSuccess = false;
	}

	public void onMemoryWarning(string _1)
	{
		Debug.Log("onMemoryWarning " + _1);
		stringToEdit = stringToEdit + " onMemoryWarning  callback is " + _1 + "\n";
		if (m_eventOnMemoryWarning != null)
		{
			m_eventOnMemoryWarning();
		}
	}

	public void onShareSuccess(string _1)
	{
		Debug.Log("onShareSuccess " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onShareSuccess" + _1);
		Debug.Log("onShareSuccess:" + _1);
		if (EventOnDoShareCallBack != null)
		{
			EventOnDoShareCallBack(obj: true);
		}
	}

	public void onShareFailed(string _1)
	{
		Debug.Log("onShareFailed " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onShareFailed" + _1);
		Debug.Log("onShareFailed:" + _1);
		if (EventOnDoShareCallBack != null)
		{
			EventOnDoShareCallBack(obj: false);
		}
	}

	public void onShareCancel(string _1)
	{
		Debug.Log("onShareCancel " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onShareCancel" + _1);
		Debug.Log("onShareCancel:" + _1);
		if (EventOnDoShareCancel != null)
		{
			EventOnDoShareCancel();
		}
	}

	private void onGetImagePathFailed(string _1)
	{
		Debug.Log("onGetImagePathFailed " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onGetImagePathFailed" + _1);
	}

	private void onGetImagePathSuccess(string _1)
	{
		Debug.Log("onGetImagePathSuccess " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onGetImagePathSuccess" + _1);
	}

	public void onRecordStartSuccess(string _1)
	{
		Debug.Log("onRecordStartSuccess " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onShareCancel" + _1);
	}

	public void onRecordStartFail(string _1)
	{
		Debug.Log("onRecordStartFail " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onShareCancel" + _1);
	}

	public void onRecordStopSuccess(string _1)
	{
		Debug.Log("onRecordStopSuccess " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onShareCancel" + _1);
	}

	public void onRecordStopFail(string _1)
	{
		Debug.Log("onRecordStopFail " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onShareCancel" + _1);
	}

	public void onBoradcastSuccess(string _1)
	{
		Debug.Log("onBoradcastSuccess " + _1);
		showAndroidToast("onShareCancel" + _1);
	}

	public void onBoradcastFail(string _1)
	{
		Debug.Log("onBoradcastFail " + _1);
		showAndroidToast("onShareCancel" + _1);
	}

	public void onDoQuestionSuccess(string _1)
	{
		Debug.Log("onDoQuestionSuccess " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onDoQuestionSuccess" + _1);
	}

	public void onDoQuestionFailed(string _1)
	{
		Debug.Log("onDoQuestionFailed " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onDoQuestionFailed" + _1);
	}

	public void oncallWebViewSuccess(string _1)
	{
		Debug.Log("oncallWebViewSuccess " + _1);
		JsonData jsonData = JsonMapper.ToObject(_1);
		_ = (string)jsonData["message"];
		showAndroidToast("oncallWebViewSuccess" + _1);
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

	public void oncallWebViewFailed(string _1)
	{
		Debug.Log("oncallWebViewFailed " + _1);
		JsonData jsonData = JsonMapper.ToObject(_1);
		_ = (string)jsonData["message"];
		showAndroidToast("oncallWebViewFailed" + _1);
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

	public void oncallWebViewCancel(string _1)
	{
		Debug.Log("oncallWebViewCancel " + _1);
		JsonData jsonData = JsonMapper.ToObject(_1);
		_ = (string)jsonData["message"];
		showAndroidToast("oncallWebViewCancel" + _1);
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
		Singleton<EventManager>.Instance._0024VNb(EventID.SDK_WEBVIEW, _1: true);
		Debug.Log("onWebViewOpen ");
	}

	public void onWebViewClose()
	{
		Singleton<EventManager>.Instance._0024VNb(EventID.SDK_WEBVIEW, _1: false);
		Debug.Log("onWebViewClose ");
	}

	private void onQRLoginSuccess(string _1)
	{
		Debug.Log("onQRLoginSuccess " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onQRLoginSuccess" + _1);
		if (EventOnQRLoginCallBack != null)
		{
			EventOnQRLoginCallBack(obj: true);
		}
	}

	private void onQRLoginFailed(string _1)
	{
		Debug.Log("onQRLoginFailed " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onQRLoginFailed" + _1);
		if (EventOnQRLoginCallBack != null)
		{
			EventOnQRLoginCallBack(obj: false);
		}
	}

	private void onQRLoginCancel(string _1)
	{
		Debug.Log("onQRLoginCancel " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onQRLoginCancel" + _1);
		if (EventOnQRLoginCallBack != null)
		{
			EventOnQRLoginCallBack(obj: false);
		}
	}

	public void onDoSaveImageToPhotoLibrarySuccess(string _1)
	{
		Debug.Log("onDoSaveImageToPhotoLibrarySuccess " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onDoSaveImageToPhotoLibrarySuccess" + _1);
		if (EventOnSaveImageRet != null)
		{
			EventOnSaveImageRet(obj: true);
		}
	}

	public void onDoSaveImageToPhotoLibraryFailed(string _1)
	{
		Debug.Log("onDoSaveImageToPhotoLibraryFailed " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onDoSaveImageToPhotoLibraryFailed" + _1);
		if (EventOnSaveImageRet != null)
		{
			EventOnSaveImageRet(obj: false);
		}
	}

	private void onBindGuestSuccess(string _1)
	{
		Debug.Log("onBindGuestSuccess " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onBindGuestSuccess" + _1);
		if (EventOnBindGuestEnd != null)
		{
			EventOnBindGuestEnd();
		}
	}

	private void onBindGuestFailed(string _1)
	{
		Debug.Log("onBindGuestFailed " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onBindGuestFailed" + _1);
		if (EventOnBindGuestEnd != null)
		{
			EventOnBindGuestEnd();
		}
	}

	private void onBindGuestCancel(string _1)
	{
		Debug.Log("onBindGuestCancel " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onBindGuestCancel" + _1);
		if (EventOnBindGuestEnd != null)
		{
			EventOnBindGuestEnd();
		}
	}

	private void onLangueChangeSuccess(string _1)
	{
		Debug.Log("onLangueChangeSuccess" + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onLangueChangeSuccess" + _1);
	}

	private void onLangueChangeFailed(string _1)
	{
		Debug.Log("onLangueChangeFailed " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onLangueChangeFailed" + _1);
	}

	private void onUnBindSuccess(string _1)
	{
		Debug.Log("onUnBindSuccess " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onUnBindSuccess" + _1);
	}

	private void onUnBindFailed(string _1)
	{
		Debug.Log("onUnBindFailed " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onUnBindFailed" + _1);
	}

	private void onUnBindCancel(string _1)
	{
		Debug.Log("onUnBindCancel " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onUnBindCancel" + _1);
	}

	private void onRequestPermissionSuccess(string _1)
	{
		Debug.Log("onRequestPermissionSuccess " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onRequestPermissionSuccess" + _1);
	}

	private void onRequestPermissionFailed(string _1)
	{
		Debug.Log("onRequestPermissionFailed " + _1);
		_ = (string)JsonMapper.ToObject(_1)["message"];
		showAndroidToast("onRequestPermissionFailed" + _1);
	}

	public void onNoticeCenterStateSuccess(string _1)
	{
		Debug.Log("onNoticeCenterStateSuccess " + _1);
		try
		{
			string text = JsonMapper.ToObject(_1)["data"].ToString();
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
			Debug.LogError("onNoticeCenterStateSuccess 解析失败 :" + _1);
		}
	}

	public void onNoticeCenterStateFailed(string _1)
	{
		Debug.Log("onNoticeCenterStateFailed " + _1);
		JsonData jsonData = JsonMapper.ToObject(_1);
		string obj = (string)jsonData["data"];
		_ = (string)jsonData["message"];
		_ = (string)jsonData["notice_id"];
		if (EventOnNoticeCenterStateFailed != null)
		{
			EventOnNoticeCenterStateFailed(obj);
		}
	}

	private void onSingalFileDownloadSuccess(string _1)
	{
		Debug.Log("onSingalFileDownloadSuccess " + _1);
		JsonData jsonData = JsonMapper.ToObject(_1);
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
				Debug.LogError("onSingalFileDownloadSuccess 解析失败 :" + _1);
			}
		}
	}

	private void onConfigurationChangedWindows(string _1)
	{
		Debug.Log("onConfigurationChangedWindows " + _1);
		JsonData jsonData = JsonMapper.ToObject(_1);
		int num = (int)jsonData["width"];
		int num2 = (int)jsonData["heigh"];
		showAndroidToast("onConfigurationChangedWindows success:" + num + "*" + num2);
		Singleton<QualityManager>.Instance._0024apb(num, num2, _1: true);
	}

	public static string GetLastErrorMsg()
	{
		return msLastErrorMsg;
	}

	public void showAndroidToast(string _1)
	{
		msLastErrorMsg = _1;
	}

	public void verifyToken(string _1)
	{
	}

	private IEnumerator Perform(IEnumerator _1, Action _1 = null)
	{
		_1 = _1 ?? ((Action)(() =>
		{
		}));
		yield return StartCoroutine(_1);
		_1();
	}

	public static void DoCoroutine(IEnumerator _1, Action _1 = null)
	{
		_instance.StartCoroutine(_instance.Perform(_1, _1));
	}

	public string MakeRoleExchangeCode(string _1, string _1, string _1, string _1)
	{
		string text = "#" + _1 + "#" + _1 + "#" + _1 + "#" + _1 + "#";
		string text2 = ToCRC16(text + "MakeRoleExchangeCode");
		return text + text2;
	}

	public string ToCRC16(string _1)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(_1);
		byte[] array = CRC16(bytes);
		StringBuilder stringBuilder = new StringBuilder(4);
		stringBuilder.Append(Convert.ToString(array[0], 16).PadLeft(2, '0'));
		stringBuilder.Append(Convert.ToString(array[1], 16).PadLeft(2, '0'));
		return stringBuilder.ToString().ToUpper();
	}

	public byte[] CRC16(byte[] _1)
	{
		int num = _1.Length;
		if (num > 0)
		{
			ushort num2 = ushort.MaxValue;
			for (int i = 0; i < num; i++)
			{
				num2 ^= _1[i];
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

	private void InitLoginResult(string _1)
	{
		JsonData jsonData = JsonMapper.ToObject(_1);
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
