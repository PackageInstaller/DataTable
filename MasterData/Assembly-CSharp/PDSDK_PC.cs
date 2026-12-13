using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public class PDSDK_PC
{
	private static int webViewEnable = 1;

	private static string gameInfo = "";

	private static JsonData commonPropertyJson;

	private static string userToken = "";

	private static string loginType = "";

	private static string deviceId;

	public static string testUserId = "";

	private static string _goodsName;

	private static int _goodsNumber;

	private static string _goodsId;

	private static string _goodsRegisterId;

	private static double _goodsPrice;

	private static string _customparams;

	private static string _goodsDes;

	private static string qqhAppkey = "1448278612076";

	private static string hxsyAppkey = "1480042163929";

	private static string countersideAppkey = "1587032750544.1592537520284.1592537556170";

	private static string _login_customparams = "";

	private static string _webviewAction = "";

	private static string SEPARATOR = Encoding.ASCII.GetString(new byte[1] { 1 });

	private static string INNER_SEPARATOR = Encoding.ASCII.GetString(new byte[1] { 2 });

	private static string mbi_version = "1.0";

	private static string mbi_cps_id = "";

	private static string CMBI_SDK_INIT_SUCCESS_ID = "4";

	private static string CMBI_SDK_LOGIN_START_ID = "5";

	private static string CMBI_SDK_LOGIN_SUCCESS_ID = "6";

	private static long lastSentAdOnlineTicks = DateTime.Now.Ticks / 10000;

	private static int lastSentAdOnlineMinute = 0;

	private static long lastAASTicks = DateTime.Now.Ticks;

	private static string config_path = Application.streamingAssetsPath + "/commonProperty";

	private static string config_path_d = Application.streamingAssetsPath + "/commonPropertyD";

	private static string counterside_notice_path = Application.streamingAssetsPath + "/notice/index.html";

	private static string cps_path = Application.streamingAssetsPath + "/cpsid";

	private static int aas_certificate = 0;

	private static int aas_aas = 0;

	private static string aas_idcard = "";

	private static long aas_cdate = 0L;

	private static long aas_create = 0L;

	private static int aas_isAdUser = 0;

	private static int aas_isRealName = 0;

	private static string aas_userId = "";

	private static string aas_id_token = "";

	private static long aas_polling = -1L;

	private static string loginResultJson = "";

	private const string kSDKLanguage = "kSDKLanguage";

	private const string m_SDKDefaultLanguage = "en";

	private static List<string> m_EUCpuntryCodeList = new List<string>
	{
		"AT", "BE", "BG", "CH", "CZ", "DE", "DK", "EE", "ES", "FI",
		"FR", "GB", "GR", "HR", "HU", "IE", "IT", "IS", "LT", "LV",
		"MC", "MD", "MT", "NL", "NO", "PL", "PT", "RO", "RU", "SE",
		"SK", "SM", "UA", "UK", "VA", "YU"
	};

	public static string SDKLanguage { get; private set; }

	private static string Platform_account_url => getCommonProperty("platform_account_url");

	private static string LoginUrl
	{
		get
		{
			if (getCommonProperty("debug_mode", "0") == "1")
			{
				return getCommonProperty("debug_account_url") + getCommonProperty("loginPath");
			}
			return Platform_account_url + getCommonProperty("loginPath");
		}
	}

	private static string UsercenterUrl
	{
		get
		{
			if (getCommonProperty("debug_mode", "0") == "1")
			{
				return getCommonProperty("debug_account_url") + getCommonProperty("userCenterPath");
			}
			return Platform_account_url + getCommonProperty("userCenterPath");
		}
	}

	private static string AasTipsUrl
	{
		get
		{
			if (getCommonProperty("debug_mode", "0") == "1")
			{
				return getCommonProperty("debug_account_url") + getCommonProperty("aasPath");
			}
			return Platform_account_url + getCommonProperty("aasPath");
		}
	}

	private static string AccountOpenLoginUrl
	{
		get
		{
			string text = "/account/user/login/open.do";
			if (getCommonProperty("debug_mode", "0") == "1")
			{
				return getCommonProperty("debug_account_pro_url") + text;
			}
			return getCommonProperty("platform_account_pro_url") + text;
		}
	}

	private static string Platform_webview_url
	{
		get
		{
			string text = "/html/dispatch/list.html";
			if (getCommonProperty("debug_mode", "0") == "1")
			{
				return getCommonProperty("debug_webview_url") + text;
			}
			return getCommonProperty("platform_webview_url") + text;
		}
	}

	private static string Platform_pay_forbidden_url
	{
		get
		{
			string text = "/pay/forbidden/index.html?";
			if (getCommonProperty("debug_mode", "0") == "1")
			{
				return getCommonProperty("debug_webview_url") + text;
			}
			return getCommonProperty("platform_webview_url") + text;
		}
	}

	private static string Platform_pay_payback_url
	{
		get
		{
			string text = "/pay/payback/index.html?appKey=" + getCommonProperty("app_key");
			if (getCommonProperty("platform", "Zlongame") == "Zlongame")
			{
				text = "/html" + text;
			}
			if (getCommonProperty("debug_mode", "0") == "1")
			{
				return getCommonProperty("debug_webview_url") + text;
			}
			return getCommonProperty("platform_webview_url") + text;
		}
	}

	private static string GetProductsListUrl
	{
		get
		{
			string text = "";
			if (getCommonProperty("app_key") != qqhAppkey)
			{
				text = "/" + getCommonProperty("app_key");
			}
			string text2 = "/sdk-service" + text + "/goods/goodslist.json";
			if (getCommonProperty("debug_mode", "0") == "1")
			{
				return getCommonProperty("debug_billing_url") + text2;
			}
			return getCommonProperty("platform_billing_url") + text2;
		}
	}

	private static string BillingCreateOrderUrl
	{
		get
		{
			string text = "";
			if (getCommonProperty("app_key") != qqhAppkey)
			{
				text = "/" + getCommonProperty("app_key");
			}
			string text2 = "/sdk-service" + text + "/order/serverCreate.json";
			if (getCommonProperty("debug_mode", "0") == "1")
			{
				return getCommonProperty("debug_billing_url") + text2;
			}
			return getCommonProperty("platform_billing_url") + text2;
		}
	}

	private static string BillingCreateOrderAntiUrl
	{
		get
		{
			string text = "";
			if (getCommonProperty("app_key") != qqhAppkey)
			{
				text = "/" + getCommonProperty("app_key");
			}
			string text2 = "/sdk-service" + text + "/order/serverCreateAnti.json";
			if (getCommonProperty("debug_mode", "0") == "1")
			{
				return getCommonProperty("debug_billing_url") + text2;
			}
			return getCommonProperty("platform_billing_url") + text2;
		}
	}

	private static string BillingVerifyOrderUrl
	{
		get
		{
			string text = "";
			if (getCommonProperty("app_key") != qqhAppkey)
			{
				text = "/" + getCommonProperty("app_key");
			}
			string text2 = "/sdk-service" + text + "/order/verifyOrder.json";
			if (getCommonProperty("debug_mode", "0") == "1")
			{
				return getCommonProperty("debug_billing_url") + text2;
			}
			return getCommonProperty("platform_billing_url") + text2;
		}
	}

	private static string BillingPayBackUrl
	{
		get
		{
			string text = "";
			if (getCommonProperty("app_key") != qqhAppkey)
			{
				text = "/" + getCommonProperty("app_key");
			}
			string text2 = "/sdk-service" + text + "/order/orderPayback.json";
			if (getCommonProperty("debug_mode", "0") == "1")
			{
				return getCommonProperty("debug_billing_url") + text2;
			}
			return getCommonProperty("platform_billing_url") + text2;
		}
	}

	private static string OrderPayUrl
	{
		get
		{
			string commonProperty = getCommonProperty("channel_id");
			if (getCommonProperty("channel_id") == "1000000002")
			{
				commonProperty = getCommonProperty("ecid");
			}
			string text = "/pay-service/pcpay/create/" + getCommonProperty("app_key") + "/" + commonProperty;
			if (getCommonProperty("debug_mode", "0") == "1")
			{
				return getCommonProperty("debug_pay_url") + text;
			}
			return getCommonProperty("platform_pay_url") + text;
		}
	}

	private static string OrderPayGamebeansUrl
	{
		get
		{
			string commonProperty = getCommonProperty("app_key");
			string commonProperty2 = getCommonProperty("channel_id");
			if (getCommonProperty("channel_id") == "1000000002")
			{
				commonProperty2 = getCommonProperty("ecid");
			}
			string text = "/sdk-service/" + commonProperty + "/rweb/" + commonProperty + "/" + commonProperty2 + "/mycardpaypage";
			if (getCommonProperty("debug_mode", "0") == "1")
			{
				return getCommonProperty("debug_billing_url") + text;
			}
			return getCommonProperty("platform_billing_url") + text;
		}
	}

	private static string OrderPayGlobalUrl
	{
		get
		{
			string commonProperty = getCommonProperty("app_key");
			string commonProperty2 = getCommonProperty("channel_id");
			if (getCommonProperty("channel_id") == "1000000002")
			{
				commonProperty2 = getCommonProperty("ecid");
			}
			string text = "/payview/" + commonProperty + "/" + commonProperty2 + "/index.html";
			if (getCommonProperty("debug_mode", "0") == "1")
			{
				return getCommonProperty("debug_webview_url") + text;
			}
			return getCommonProperty("platform_webview_url") + text;
		}
	}

	private static string GetNewVersionUrl
	{
		get
		{
			string text = "";
			if (getCommonProperty("app_key") != qqhAppkey)
			{
				text = "/" + getCommonProperty("app_key");
			}
			string text2 = "/sdk-service" + text + "/version/getNewVersion.json";
			if (getCommonProperty("debug_mode", "0") == "1")
			{
				return getCommonProperty("debug_billing_url") + text2;
			}
			return getCommonProperty("platform_billing_url") + text2;
		}
	}

	private static string WxCreateOrderUrl
	{
		get
		{
			string text = "/" + getCommonProperty("app_key");
			string text2 = "/pay-service/pay/create" + text + "/wechatweb";
			if (getCommonProperty("debug_mode", "0") == "1")
			{
				return getCommonProperty("debug_pay_url") + text2;
			}
			return getCommonProperty("platform_pay_url") + text2;
		}
	}

	private static string WxQrcodeUrl
	{
		get
		{
			if (getCommonProperty("debug_mode", "0") == "1")
			{
				return getCommonProperty("debug_account_url") + "/passport/redirect_login.zlongame?action=payPage";
			}
			if (getCommonProperty("platform", "Zlongame") == "GameBeans")
			{
				return "http://account.game-beans.com:9080/passport/redirect_login.zlongame?action=payPage";
			}
			return "http://account.zlongame.com:9080/passport/redirect_login.zlongame?action=payPage";
		}
	}

	public static void OpenWebBrowser(string _1, int _1, int _1, bool _1 = true)
	{
		if (webViewEnable != 0)
		{
			_1 += "&lang=";
			_1 += SDKLanguage;
			_1 += "&country=";
			_1 += GetSysCountry();
			Debug.Log("OpenWebBrowser : " + _1);
			PDWebViewManager.Manager.OpenWebBrowser(_1, _1, _1, _1);
		}
	}

	public static void EncryptCommonProperty()
	{
		byte[] array = File.ReadAllBytes(config_path_d);
		if (array == null)
		{
			return;
		}
		for (int i = 0; i <= array.Length - 1; i++)
		{
			if (i % 2 == 0)
			{
				array[i] ^= 100;
			}
			else
			{
				array[i] ^= 55;
			}
		}
		File.WriteAllBytes(config_path, array);
	}

	public static void Init()
	{
		byte[] array = null;
		if (File.Exists(config_path_d))
		{
			try
			{
				array = File.ReadAllBytes(config_path_d);
			}
			catch (Exception)
			{
			}
		}
		else
		{
			try
			{
				array = File.ReadAllBytes(config_path);
				for (int i = 0; i <= array.Length - 1; i++)
				{
					if (i % 2 == 0)
					{
						array[i] ^= 100;
					}
					else
					{
						array[i] ^= 55;
					}
				}
			}
			catch (Exception)
			{
				array = null;
			}
		}
		if (array == null)
		{
			return;
		}
		commonPropertyJson = JsonMapper.ToObject(Encoding.UTF8.GetString(array));
		PrintActiveLog();
		PrintAdCPSLog();
		PrintAdEventLog_activate();
		PrintAdEventLog_remain();
		PDSDK.DoCoroutine(GET_NEWVERSION(GetNewVersionUrl));
		JsonData jsonData = new JsonData();
		jsonData["state_code"] = "400";
		jsonData["message"] = "pcinitsuccess";
		jsonData["data"] = "";
		if (PlayerPrefs.HasKey("kSDKLanguage"))
		{
			if (PlayerPrefs.GetString("kSDKLanguage").Length > 0)
			{
				SDKLanguage = PlayerPrefs.GetString("kSDKLanguage");
			}
			else
			{
				SDKLanguage = "en";
			}
		}
		else
		{
			SDKLanguage = "en";
		}
		PrintGameEventLog(CMBI_SDK_INIT_SUCCESS_ID, "");
		PDSDK.Instance.onInitSuccess(jsonData.ToJson());
	}

	public static void setCommonProperty(string _1, string _1)
	{
		commonPropertyJson[_1] = _1;
	}

	public static string getCommonProperty(string _1, string _1 = "")
	{
		if (commonPropertyJson != null && ((IDictionary)commonPropertyJson).Contains((object)_1))
		{
			return (string)commonPropertyJson[_1];
		}
		return _1;
	}

	public static void Login(string _1)
	{
		Debug.Log("pc Login ");
		PrintGameEventLog(CMBI_SDK_LOGIN_START_ID, "");
		string text = string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(LoginUrl + "&deviceId=", GetDeviceID()), "&appKey="), getCommonProperty("app_key")), "&customParams="), _1), "&channel="), getCommonProperty("channel_id")), "&ecid="), getCommonProperty("ecid"));
		_login_customparams = _1;
		OpenWebBrowser(text, 400, 450, _1: false);
	}

	public static void Login()
	{
		Login(_login_customparams);
	}

	public static string UserLoginType()
	{
		Debug.Log("pdsdk_pc UserLoginType: " + loginType);
		if (loginType == "")
		{
			return "guest";
		}
		if (loginType == "true_null")
		{
			return "zlongame";
		}
		if (loginType == "false_null")
		{
			return "guest";
		}
		int num = loginType.IndexOf("_");
		if (num != -1)
		{
			return loginType.Substring(num + 1);
		}
		return "zlongame";
	}

	public static void Logout(string _1)
	{
		Debug.Log("pc Logout ");
		PDWebViewManager.Manager.ClearCookie();
		JsonData jsonData = new JsonData();
		jsonData["customparams"] = _1;
		PDSDK.Instance.onLogoutSuccess(jsonData.ToJson());
		aas_polling = 0L;
		AasRequest("end");
	}

	public static void StartGame(string _1)
	{
		Debug.Log("pc StartGame : " + _1);
		gameInfo = _1;
		PrintLoginLog();
		PrintAdEventLog("startgame", "");
		CheckPayBack();
	}

	public static void CheckPayBack()
	{
		Debug.Log("pc CheckPayBack ");
		PDSDK.DoCoroutine(GET_PAYBACK(BillingPayBackUrl));
	}

	public static void GetProductsList()
	{
		Debug.Log("pc GetProductsList  ");
		PDSDK.DoCoroutine(GET_GOODSLIST(GetProductsListUrl));
	}

	public static void DoPay(string _1, int _1, string _1, string _1, double _1, string _1, string _1)
	{
		Debug.Log("pc DoPay ");
		_goodsName = _1;
		_goodsNumber = _1;
		_goodsId = _1;
		_goodsRegisterId = _1;
		_goodsPrice = _1;
		_customparams = _1;
		_goodsDes = _1;
		if (getCommonProperty("pc_store") == "steam")
		{
			PDSDK.DoCoroutine(GET_CREATORDER(BillingCreateOrderUrl));
		}
		else if (getCommonProperty("pc_store") == "global")
		{
			PDSDK.DoCoroutine(GET_CREATORDER(BillingCreateOrderUrl));
		}
		else
		{
			if (getCommonProperty("platform", "Zlongame") == "SEA")
			{
				string text = "";
				text = ((!(getCommonProperty("debug_mode", "0") == "1")) ? getCommonProperty("platform_pay_url") : getCommonProperty("debug_pay_url"));
				if (text != "")
				{
					Application.OpenURL(text);
				}
				else
				{
					onPcPayCancel("");
				}
				return;
			}
			if (getCommonProperty("platform", "Zlongame") != "Zlongame" && getCommonProperty("platform", "Zlongame") != "GameBeans")
			{
				OpenWebBrowser(Platform_pay_forbidden_url, 918, 512);
				return;
			}
			if (getCommonProperty("platform", "Zlongame") == "Zlongame")
			{
				PDSDK.DoCoroutine(GET_CREATORDER(BillingCreateOrderAntiUrl));
			}
			else
			{
				PDSDK.DoCoroutine(GET_CREATORDER(BillingCreateOrderUrl));
			}
		}
		PrintAdEventLog("create_order", "");
	}

	public static void OpenCertificationReal()
	{
		OpenWebBrowser(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(LoginUrl + "&deviceId=", GetDeviceID()), "&appKey="), getCommonProperty("app_key")), "&channel="), getCommonProperty("channel_id")), "&ecid="), getCommonProperty("ecid")), "&userid="), aas_userId), "&token="), userToken), "&authpop=show"), 456, 623, _1: false);
	}

	public static void UserCenter()
	{
		Debug.Log("pc UserCenter ");
		if (gameInfo == null || gameInfo.Length == 0)
		{
			return;
		}
		JsonData jsonData = JsonMapper.ToObject(gameInfo);
		if (((IDictionary)jsonData).Contains((object)"GameUid"))
		{
			_ = (string)jsonData["GameUid"];
			if (testUserId != "")
			{
				_ = testUserId;
			}
		}
		string text = "";
		if (((IDictionary)jsonData).Contains((object)"RoleId"))
		{
			text = (string)jsonData["RoleId"];
		}
		string text2 = "";
		if (((IDictionary)jsonData).Contains((object)"RoleLevel"))
		{
			text2 = (string)jsonData["RoleLevel"];
		}
		string text3 = "";
		if (((IDictionary)jsonData).Contains((object)"ServerId"))
		{
			text3 = (string)jsonData["ServerId"];
		}
		string s = "";
		if (((IDictionary)jsonData).Contains((object)"ServerName"))
		{
			s = (string)jsonData["ServerName"];
			s = WWW.EscapeURL(s);
		}
		string s2 = "";
		if (((IDictionary)jsonData).Contains((object)"GameName"))
		{
			s2 = (string)jsonData["GameName"];
			s2 = WWW.EscapeURL(s2);
		}
		int num = 0;
		if (((IDictionary)jsonData).Contains((object)"Balance"))
		{
			num = (int)jsonData["Balance"];
		}
		string s3 = "";
		if (((IDictionary)jsonData).Contains((object)"PartyName"))
		{
			s3 = (string)jsonData["PartyName"];
			s3 = WWW.EscapeURL(s3);
		}
		int num2 = 0;
		if (((IDictionary)jsonData).Contains((object)"VipLevel"))
		{
			num2 = (int)jsonData["VipLevel"];
		}
		string usercenterUrl = UsercenterUrl;
		usercenterUrl += "&userid=";
		usercenterUrl += aas_userId;
		usercenterUrl += "&device=";
		usercenterUrl += GetDeviceID();
		usercenterUrl += "&token=";
		usercenterUrl += userToken;
		usercenterUrl += "&channelId=";
		usercenterUrl += getCommonProperty("channel_id");
		if (getCommonProperty("channel_id") == "1000000002")
		{
			usercenterUrl += "&ecid=";
			usercenterUrl += getCommonProperty("ecid");
		}
		usercenterUrl += "&roleid=";
		usercenterUrl += text;
		usercenterUrl += "&rolelevel=";
		usercenterUrl += text2;
		usercenterUrl += "&serverid=";
		usercenterUrl += text3;
		usercenterUrl += "&servername=";
		usercenterUrl += WWW.EscapeURL(s);
		usercenterUrl += "&gamename=";
		usercenterUrl += WWW.EscapeURL(s2);
		usercenterUrl += "&balance=";
		usercenterUrl += num;
		usercenterUrl += "&partyname=";
		usercenterUrl += WWW.EscapeURL(s3);
		usercenterUrl += "&viplevel=";
		usercenterUrl += num2;
		usercenterUrl += "&logintype=";
		usercenterUrl += UserLoginType();
		usercenterUrl += "&isaduser=";
		usercenterUrl += aas_isAdUser;
		OpenWebBrowser(usercenterUrl, 1136, 640);
	}

	public static void OpenAasTips(int _1, int _1)
	{
		string text = "";
		switch (_1)
		{
		default:
			return;
		case 1:
			text = "retry_finished_pre";
			break;
		case 2:
			text = "retry_finished";
			break;
		case 3:
			text = "child_guard_pre";
			break;
		case 4:
			text = "child_guard";
			break;
		case 5:
			text = "retry_pay";
			break;
		case 6:
			text = "child_guard_pay";
			break;
		}
		OpenWebBrowser(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(AasTipsUrl + text, "&deviceId="), GetDeviceID()), "&appKey="), getCommonProperty("app_key")), "&channel="), getCommonProperty("channel_id")), "&ecid="), getCommonProperty("ecid")), "&userid="), aas_userId), "&token="), userToken), "&remainTime="), _1.ToString()), 456, 623, _1: false);
	}

	public static void Exit()
	{
		Debug.Log("pc Exit ");
		PDSDK.Instance.onExitSuccess("{\"data\":\"\",\"message\":\"\"}");
	}

	public static string GetDeviceID()
	{
		if (deviceId == null)
		{
			string text = "deviceid";
			if (IsRegeditExist(text))
			{
				deviceId = GetRegedit(text);
			}
			else
			{
				deviceId = "UNITYPC" + INNER_SEPARATOR + SystemInfo.deviceUniqueIdentifier + INNER_SEPARATOR + Guid.NewGuid().ToString();
				SetRegedit(text, deviceId);
			}
		}
		return deviceId;
	}

	private static bool IsRegeditExist(string _1)
	{
		try
		{
			return PlayerPrefs.HasKey(_1);
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static void SetRegedit(string _1, string _1)
	{
		try
		{
			PlayerPrefs.SetString(_1, _1);
		}
		catch (Exception ex)
		{
			Debug.Log("SetRegedit " + ex.Message);
		}
	}

	private static string GetRegedit(string _1)
	{
		try
		{
			return PlayerPrefs.GetString(_1);
		}
		catch (Exception ex)
		{
			Debug.Log("GetRegedit " + ex.Message);
			return "";
		}
	}

	public static void WebInvestigation()
	{
		if (gameInfo == null || gameInfo.Length == 0)
		{
			return;
		}
		JsonData jsonData = JsonMapper.ToObject(gameInfo);
		string text = "";
		if (((IDictionary)jsonData).Contains((object)"GameUid"))
		{
			text = (string)jsonData["GameUid"];
			if (testUserId != "")
			{
				text = testUserId;
			}
		}
		string text2 = "";
		if (((IDictionary)jsonData).Contains((object)"RoleId"))
		{
			text2 = (string)jsonData["RoleId"];
		}
		string text3 = "";
		if (((IDictionary)jsonData).Contains((object)"RoleLevel"))
		{
			text3 = (string)jsonData["RoleLevel"];
		}
		string platform_webview_url = Platform_webview_url;
		string text4 = DateTime.Now.ToString("MM/dd/yy HH:mm:ss");
		string text5 = "ecDzNFx-:$^/ E})K]'#CIXiV";
		string text6 = Encrypt_MD5(text + text2 + text3 + text4 + text5);
		platform_webview_url += "?a=";
		platform_webview_url += WWW.EscapeURL(WWW.EscapeURL(decode(text, 120)));
		platform_webview_url += "&r=";
		platform_webview_url += WWW.EscapeURL(WWW.EscapeURL(decode(text2, 8)));
		platform_webview_url += "&l=";
		platform_webview_url += WWW.EscapeURL(WWW.EscapeURL(decode(text3, 15)));
		platform_webview_url += "&s=";
		platform_webview_url += WWW.EscapeURL(WWW.EscapeURL(decode(text6, 64)));
		platform_webview_url += "&t=";
		platform_webview_url += WWW.EscapeURL(WWW.EscapeURL(decode(text4, 19)));
		platform_webview_url += "&k=";
		platform_webview_url += getCommonProperty("app_key");
		platform_webview_url += "&c=";
		platform_webview_url += getCommonProperty("channel_id");
		OpenWebBrowser(platform_webview_url, 1136, 640);
	}

	public static void CallWebView(string _1, int _1, int _1, string _1, string _1)
	{
		Debug.Log("pc CallWebView ");
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string s = "";
		string s2 = "";
		int num = 0;
		string s3 = "";
		int num2 = 0;
		if (gameInfo != null && gameInfo.Length != 0)
		{
			JsonData jsonData = JsonMapper.ToObject(gameInfo);
			if (((IDictionary)jsonData).Contains((object)"GameUid"))
			{
				text = (string)jsonData["GameUid"];
				if (testUserId != "")
				{
					text = testUserId;
				}
			}
			if (((IDictionary)jsonData).Contains((object)"RoleId"))
			{
				text2 = (string)jsonData["RoleId"];
			}
			if (((IDictionary)jsonData).Contains((object)"RoleLevel"))
			{
				text3 = (string)jsonData["RoleLevel"];
			}
			if (((IDictionary)jsonData).Contains((object)"ServerId"))
			{
				text4 = (string)jsonData["ServerId"];
			}
			if (((IDictionary)jsonData).Contains((object)"ServerName"))
			{
				s = (string)jsonData["ServerName"];
				s = WWW.EscapeURL(s);
			}
			if (((IDictionary)jsonData).Contains((object)"GameName"))
			{
				s2 = (string)jsonData["GameName"];
				s2 = WWW.EscapeURL(s2);
			}
			if (((IDictionary)jsonData).Contains((object)"Balance"))
			{
				num = (int)jsonData["Balance"];
			}
			if (((IDictionary)jsonData).Contains((object)"PartyName"))
			{
				s3 = (string)jsonData["PartyName"];
				s3 = WWW.EscapeURL(s3);
			}
			if (((IDictionary)jsonData).Contains((object)"VipLevel"))
			{
				num2 = (int)jsonData["VipLevel"];
			}
		}
		if (countersideAppkey.Contains(getCommonProperty("app_key")) && _1.Equals("notice"))
		{
			string text5 = counterside_notice_path + "?qatype=";
			text5 = ((!(getCommonProperty("debug_mode", "0") == "1")) ? (text5 + "0&appkey=") : (text5 + "1&appkey="));
			text5 += getCommonProperty("app_key");
			text5 += "&channelId=";
			text5 += getCommonProperty("channel_id");
			if (getCommonProperty("channel_id") == "1000000002")
			{
				text5 += "&ecid=";
				text5 += getCommonProperty("ecid");
			}
			_webviewAction = _1;
			PDWebViewManager.Manager.m_PageType = "webview";
			OpenWebBrowser(text5, 1136, 640);
			return;
		}
		string platform_webview_url = Platform_webview_url;
		DateTime.Now.ToString("MM/dd/yy HH:mm:ss");
		string text6 = "UIwf 8-08e30P)*_)@$e;l23r";
		DateTime dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
		long num3 = (long)(DateTime.Now - dateTime).TotalMilliseconds;
		string text7 = Encrypt_MD5(num + getCommonProperty("channel_id") + text2 + text3 + text4 + num2);
		string text8 = Encrypt_MD5(_1 + num3 + text7 + text + text6);
		platform_webview_url += "?action=";
		platform_webview_url += _1;
		platform_webview_url += "&balance=";
		platform_webview_url += num;
		platform_webview_url += "&channelId=";
		platform_webview_url += getCommonProperty("channel_id");
		if (getCommonProperty("channel_id") == "1000000002")
		{
			platform_webview_url += "&ecid=";
			platform_webview_url += getCommonProperty("ecid");
		}
		platform_webview_url += "&device=";
		platform_webview_url += GetDeviceID();
		platform_webview_url += "&rolename=";
		platform_webview_url += WWW.EscapeURL(s2);
		platform_webview_url += "&userid=";
		platform_webview_url += text;
		platform_webview_url += "&token=";
		platform_webview_url += userToken;
		platform_webview_url += "&roleid=";
		platform_webview_url += text2;
		platform_webview_url += "&rolelevel=";
		platform_webview_url += text3;
		platform_webview_url += "&serverid=";
		platform_webview_url += text4;
		platform_webview_url += "&servername=";
		platform_webview_url += WWW.EscapeURL(s);
		platform_webview_url += "&viplevel=";
		platform_webview_url += num2;
		platform_webview_url += "&partyname=";
		platform_webview_url += WWW.EscapeURL(s3);
		platform_webview_url += "&customparams=";
		platform_webview_url += WWW.EscapeURL(_1);
		platform_webview_url += "&t=";
		platform_webview_url += num3;
		platform_webview_url += "&sign=";
		platform_webview_url += text8;
		_webviewAction = _1;
		PDWebViewManager.Manager.m_PageType = "webview";
		if (_1 == 0 || _1 == 1)
		{
			OpenWebBrowser(platform_webview_url, 0, 0);
		}
		else
		{
			OpenWebBrowser(platform_webview_url, 1136, 640);
		}
	}

	public static void callCustomerServiceWeb()
	{
		string text = getCommonProperty("customer_service_url");
		if (text == "")
		{
			text = getCommonProperty("platform_webview_url") + "/html/service.html";
			Application.OpenURL(text);
		}
		Application.OpenURL(text);
	}

	public static string GetSysLangue()
	{
		_ = Application.systemLanguage;
		return Application.systemLanguage switch
		{
			SystemLanguage.English => "en", 
			SystemLanguage.French => "fr", 
			SystemLanguage.German => "de", 
			SystemLanguage.Turkish => "tr", 
			SystemLanguage.Russian => "ru", 
			SystemLanguage.Indonesian => "id", 
			SystemLanguage.Thai => "th", 
			SystemLanguage.Vietnamese => "vi", 
			SystemLanguage.Chinese => "zh-hans", 
			SystemLanguage.ChineseSimplified => "zh-hans", 
			SystemLanguage.ChineseTraditional => "zh-hant", 
			_ => "en", 
		};
	}

	public static string GetSysCountry()
	{
		return "US";
	}

	public static void SetSDKLanguage(string _1, Action<string> _1 = null)
	{
		SDKLanguage = _1;
		PlayerPrefs.SetString("kSDKLanguage", SDKLanguage);
		PlayerPrefs.Save();
		_1?.Invoke(DefaultCallbackMessage("1", "切换语言成功"));
	}

	public static bool IsEuCountry()
	{
		return m_EUCpuntryCodeList.Contains(GetSysCountry());
	}

	public static void DoOpenFBFanPage()
	{
		Application.OpenURL(getCommonProperty("facebook_fanpage_url"));
	}

	public static string GetECID()
	{
		return getCommonProperty("ecid");
	}

	public static void NoticeCenterState(int _1, string _1)
	{
		string text = "";
		text = ((!(getCommonProperty("debug_mode", "0") == "1")) ? getCommonProperty("platform_notify_url") : getCommonProperty("debug_notify_url"));
		text += "/notice-service/red/notice/singleNode.do";
		PDSDK.DoCoroutine(GET_NOTICECENTER(text, _1));
	}

	public static void AasRequest(string _1)
	{
		string text = "";
		text = ((!(getCommonProperty("debug_mode", "0") == "1")) ? getCommonProperty("platform_aas_url") : getCommonProperty("debug_aas_url"));
		if (!string.IsNullOrEmpty(text))
		{
			text += "/AASService/aas/v2/timeCheck.do";
			PDSDK.DoCoroutine(ASS_REQUEST(text, _1));
		}
	}

	public static void OpenCertification()
	{
		if (aas_certificate > 0 && aas_isRealName == 0)
		{
			OpenCertificationReal();
		}
	}

	public static void SaveImageToPhotoLibrary(string _1)
	{
		int num = _1.LastIndexOf(".");
		if (num > 0)
		{
			long ticks = DateTime.Now.Ticks;
			string path = Application.dataPath + "/Screenshots";
			string text = Application.dataPath + "/Screenshots/Screenshots_" + ticks + _1.Substring(num);
			Debug.Log("src " + _1);
			Debug.Log("dest " + text);
			try
			{
				Directory.CreateDirectory(path);
				if (File.Exists(text))
				{
					File.Delete(text);
				}
				File.Move(_1, text);
				JsonData jsonData = new JsonData();
				jsonData["state_code"] = "1500";
				jsonData["message"] = "onDoSaveImageToPhotoLibrarySuccess";
				PDSDK.Instance.onDoSaveImageToPhotoLibrarySuccess(jsonData.ToJson());
				return;
			}
			catch (Exception ex)
			{
				Debug.Log("SaveImageToPhotoLibrary failed: " + ex.ToString());
				JsonData jsonData2 = new JsonData();
				jsonData2["state_code"] = "1501";
				jsonData2["message"] = "onDoSaveImageToPhotoLibraryFailed";
				PDSDK.Instance.onDoSaveImageToPhotoLibraryFailed(jsonData2.ToJson());
				return;
			}
		}
		JsonData jsonData3 = new JsonData();
		jsonData3["state_code"] = "1501";
		jsonData3["message"] = "onDoSaveImageToPhotoLibraryFailed";
		PDSDK.Instance.onDoSaveImageToPhotoLibraryFailed(jsonData3.ToJson());
	}

	public static string GetCpsId()
	{
		if (!string.IsNullOrEmpty(mbi_cps_id))
		{
			return mbi_cps_id;
		}
		if (IsRegeditExist("CpsID"))
		{
			mbi_cps_id = GetRegedit("CpsID");
		}
		else
		{
			byte[] array = null;
			if (File.Exists(cps_path))
			{
				try
				{
					array = File.ReadAllBytes(cps_path);
				}
				catch (Exception)
				{
				}
			}
			if (array != null)
			{
				mbi_cps_id = Encoding.UTF8.GetString(array);
				SetRegedit("CpsID", mbi_cps_id);
			}
		}
		return mbi_cps_id;
	}

	public static void PrintAdCPSLog()
	{
		if (!string.IsNullOrEmpty(GetCpsId()))
		{
			string text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			_ = Screen.width + "*" + Screen.height;
			string text2 = "";
			text2 = text2 + "cps_pc" + SEPARATOR;
			text2 = text2 + text + SEPARATOR;
			text2 = text2 + getCommonProperty("app_key") + SEPARATOR;
			text2 = text2 + GetDeviceID() + SEPARATOR;
			text2 = text2 + getCommonProperty("cmbi_channel_id") + SEPARATOR;
			text2 = text2 + GetCpsId() + SEPARATOR;
			text2 += SEPARATOR;
			text2 += SEPARATOR;
			text2 += SEPARATOR;
			text2 = text2 + Screen.width + "*" + Screen.height + SEPARATOR;
			text2 = text2 + "127.0.0.1" + SEPARATOR;
			text2 = text2 + "0" + SEPARATOR;
			text2 += SEPARATOR;
			text2 += SEPARATOR;
			text2 += SEPARATOR;
			Debug.Log("pc PrintAdCPSLog " + GetCpsId());
			PDSDK.DoCoroutine(POST_SENDHTTPBILOG("adhttp", text2));
		}
	}

	public static void PrintAdEventLog(string _1, string _1)
	{
		Debug.Log("pc PrintAdEventLog " + _1);
		string text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
		string text2 = Screen.width + "*" + Screen.height;
		string text3 = "";
		text3 = text3 + text + SEPARATOR;
		text3 = text3 + GetDeviceID() + SEPARATOR;
		text3 = text3 + getCommonProperty("cmbi_channel_id") + SEPARATOR;
		text3 = text3 + mbi_version + SEPARATOR;
		text3 = text3 + INNER_SEPARATOR + getCommonProperty("ecid", "0") + INNER_SEPARATOR + SEPARATOR;
		text3 = text3 + "win" + SEPARATOR;
		text3 = text3 + "winpc" + SEPARATOR;
		text3 = text3 + text2 + SEPARATOR;
		text3 = text3 + "pcnetwork" + SEPARATOR;
		text3 = text3 + "0" + SEPARATOR;
		text3 = text3 + "1000" + SEPARATOR;
		text3 = text3 + getCommonProperty("sdk_version_name", "1.0") + SEPARATOR;
		text3 += SEPARATOR;
		text3 += SEPARATOR;
		text3 += SEPARATOR;
		text3 = text3 + GetCpsId() + SEPARATOR;
		text3 = text3 + _1 + SEPARATOR;
		text3 += _1;
		PDSDK.DoCoroutine(POST_SENDHTTPBILOG("adevent", text3));
	}

	public static void PrintAdEventLog_activate()
	{
		string text = "AdEventLog_activate_" + getCommonProperty("app_key");
		if (!IsRegeditExist(text))
		{
			PrintAdEventLog("activate", "");
			string text2 = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			SetRegedit(text, text2);
		}
	}

	public static void PrintAdEventLog_login()
	{
		string text = "AdEventLog_register_" + getCommonProperty("app_key");
		if (!IsRegeditExist(text))
		{
			PrintAdEventLog("register", "");
			string text2 = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			SetRegedit(text, text2);
		}
		PrintAdEventLog("login", "");
	}

	public static void PrintAdEventLog_purchase()
	{
		string text = "AdEventLog_first_purchase_" + getCommonProperty("app_key");
		if (!IsRegeditExist(text))
		{
			PrintAdEventLog("first_purchase", "");
			string text2 = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			SetRegedit(text, text2);
		}
		PrintAdEventLog("finish_order", "");
	}

	public static void PrintAdEventLog_remain()
	{
		string text = "AdEventLog_first_day_" + getCommonProperty("app_key");
		string text2 = "AdEventLog_print_day_" + getCommonProperty("app_key");
		string text3 = DateTime.Now.ToString("yyyy-MM-dd");
		if (!IsRegeditExist(text))
		{
			SetRegedit(text, text3);
			SetRegedit(text2, text3);
		}
		string regedit = GetRegedit(text);
		string regedit2 = GetRegedit(text2);
		if (!text3.Equals(regedit2))
		{
			int num = Convert.ToDateTime(text3).Subtract(Convert.ToDateTime(regedit)).Days + 1;
			if (num > 1 && num <= 30)
			{
				PrintAdEventLog("remain_" + num, "");
				SetRegedit(text2, text3);
			}
		}
	}

	public static void PrintAdEventLog_online()
	{
		long num = DateTime.Now.Ticks / 10000;
		if (num > lastSentAdOnlineTicks + 300000)
		{
			lastSentAdOnlineTicks = num;
			lastSentAdOnlineMinute += 5;
			if (lastSentAdOnlineMinute <= 180)
			{
				PrintAdEventLog("online_minute_" + lastSentAdOnlineMinute, "");
			}
		}
	}

	public static void PrintGameEventLog(string _1, string _1)
	{
		Debug.Log("pc PrintGameEventLog ");
		JsonData jsonData = JsonMapper.ToObject(gameInfo);
		string text = "";
		if (((IDictionary)jsonData).Contains((object)"GameUid"))
		{
			text = (string)jsonData["GameUid"];
			if (testUserId != "")
			{
				text = testUserId;
			}
		}
		string text2 = "";
		if (((IDictionary)jsonData).Contains((object)"ServerId"))
		{
			text2 = (string)jsonData["ServerId"];
		}
		string text3 = DateTime.Now.ToString("yyyyMMddHHmmss");
		string text4 = "";
		text4 = text4 + getCommonProperty("app_key") + SEPARATOR;
		text4 = text4 + mbi_version + SEPARATOR;
		text4 = text4 + "win" + SEPARATOR;
		text4 = text4 + text2 + SEPARATOR;
		text4 = text4 + getCommonProperty("cmbi_channel_id") + SEPARATOR;
		text4 = text4 + GetDeviceID() + SEPARATOR;
		text4 = text4 + text + SEPARATOR;
		text4 = text4 + "V" + mbi_version + SEPARATOR;
		text4 = text4 + text3 + SEPARATOR;
		text4 = text4 + _1 + SEPARATOR;
		text4 = text4 + "winpc" + SEPARATOR;
		text4 += _1;
		if (getCommonProperty("platform", "Zlongame") != "Zlongame")
		{
			text4 = text4 + SEPARATOR + "0";
		}
		PDSDK.DoCoroutine(POST_SENDHTTPBILOG("gameevent", text4));
	}

	public static void PrintActiveLog()
	{
		Debug.Log("pc PrintActiveLog ");
		string text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
		string text2 = "";
		text2 = text2 + text + SEPARATOR;
		text2 = text2 + GetDeviceID() + SEPARATOR;
		text2 = text2 + getCommonProperty("cmbi_channel_id") + SEPARATOR;
		text2 = text2 + mbi_version + SEPARATOR;
		text2 = text2 + "0" + SEPARATOR;
		text2 = text2 + "0" + SEPARATOR;
		text2 = text2 + "0" + SEPARATOR;
		text2 = text2 + "800*600" + SEPARATOR;
		text2 = text2 + "LAN" + SEPARATOR;
		text2 = text2 + "0" + SEPARATOR;
		text2 = text2 + "1001" + SEPARATOR;
		text2 += mbi_version;
		PDSDK.DoCoroutine(POST_SENDHTTPBILOG("active", text2));
	}

	public static void PrintLoginLog()
	{
		Debug.Log("pc PrintLoginLog ");
		string text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
		string text2 = "";
		text2 = text2 + text + SEPARATOR;
		text2 = text2 + GetDeviceID() + SEPARATOR;
		text2 = text2 + getCommonProperty("cmbi_channel_id") + SEPARATOR;
		text2 = text2 + mbi_version + SEPARATOR;
		text2 = text2 + getCommonProperty("ecid", "0") + "_" + SEPARATOR;
		text2 = text2 + "0" + SEPARATOR;
		text2 = text2 + "0" + SEPARATOR;
		text2 = text2 + "800*600" + SEPARATOR;
		text2 = text2 + "LAN" + SEPARATOR;
		text2 = text2 + "0" + SEPARATOR;
		if (getCommonProperty("platform", "Zlongame") != "Zlongame")
		{
			text2 = text2 + "0" + SEPARATOR;
		}
		JsonData jsonData = JsonMapper.ToObject(gameInfo);
		string text3 = "";
		if (((IDictionary)jsonData).Contains((object)"GameUid"))
		{
			text3 = (string)jsonData["GameUid"];
			if (testUserId != "")
			{
				text3 = testUserId;
			}
		}
		text2 = text2 + text3 + SEPARATOR;
		string text4 = "";
		if (((IDictionary)jsonData).Contains((object)"ServerId"))
		{
			text4 = (string)jsonData["ServerId"];
		}
		text2 = text2 + text4 + SEPARATOR;
		text2 = text2 + text3 + SEPARATOR;
		text2 = text2 + "2060" + SEPARATOR;
		text2 += mbi_version;
		PDSDK.DoCoroutine(POST_SENDHTTPBILOG("login", text2));
	}

	public static void PrintStartLog()
	{
		Debug.Log("pc PrintStartLog ");
		string text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
		string text2 = "";
		text2 = text2 + text + SEPARATOR;
		text2 = text2 + GetDeviceID() + SEPARATOR;
		text2 = text2 + getCommonProperty("cmbi_channel_id") + SEPARATOR;
		text2 = text2 + mbi_version + SEPARATOR;
		text2 = text2 + getCommonProperty("ecid", "0") + "_" + SEPARATOR;
		text2 = text2 + "0" + SEPARATOR;
		text2 = text2 + "0" + SEPARATOR;
		text2 = text2 + "800*600" + SEPARATOR;
		text2 = text2 + "LAN" + SEPARATOR;
		text2 = text2 + "0" + SEPARATOR;
		if (getCommonProperty("platform", "Zlongame") != "Zlongame")
		{
			text2 = text2 + "0" + SEPARATOR;
		}
		text2 = text2 + "1000" + SEPARATOR;
		text2 += mbi_version;
		PDSDK.DoCoroutine(POST_SENDHTTPBILOG("start", text2));
	}

	public static string DoSetExtData(string _1, string _1)
	{
		Debug.Log("pc DoSetExtData " + _1 + " " + _1);
		if (_1.Equals("RoleLevelUp"))
		{
			JsonData jsonData = JsonMapper.ToObject(_1);
			string text = "";
			if (((IDictionary)jsonData).Contains((object)"RoleLevel"))
			{
				text = (string)jsonData["RoleLevel"];
			}
			PrintAdEventLog("login", "levelup_" + text);
		}
		return "";
	}

	private static IEnumerator POST_SENDHTTPBILOG(string _1, string _1)
	{
		if (string.IsNullOrEmpty(getCommonProperty("platformBIBaseUrl")))
		{
			Debug.LogWarningFormat("[PDSDK_PC]POST_SENDHTTPBILOG get platformBIBaseUrl failed. logType={0}", _1);
			yield break;
		}
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("connection", "keep-alive");
		wWWForm.AddField("Charsert", "UTF-8");
		if (getCommonProperty("pre_test") == "1")
		{
			wWWForm.AddField("appkey", "tyf_" + getCommonProperty("app_key"));
		}
		else
		{
			wWWForm.AddField("appkey", getCommonProperty("app_key"));
		}
		wWWForm.AddField("type", _1);
		wWWForm.AddField("log", _1);
		WWW www = new WWW(getCommonProperty("platformBIBaseUrl"), wWWForm);
		yield return www;
		if (www.error != null)
		{
			Debug.Log("error is :" + www.error);
		}
	}

	public static void verifyToken(string _1)
	{
		if (!(getCommonProperty("debug_mode", "0") == "0"))
		{
			JsonData jsonData = JsonMapper.ToObject(_1);
			string text = (string)jsonData["data"];
			string text2 = (string)jsonData["opcode"];
			string text3 = (string)jsonData["channel_id"];
			_ = (string)jsonData["customparams"];
			PDSDK.DoCoroutine(GET_SUPERME(getCommonProperty("debug_billing_url") + "/sdk-gameserver/" + getCommonProperty("app_key") + "/superme?version=1.1", text, text2, text3));
		}
	}

	public static void onLoginSuccess(string _1)
	{
		Debug.Log("pcsss onLoginSuccess : " + _1);
		JsonData jsonData = JsonMapper.ToObject(_1)[0];
		if (int.Parse(jsonData["status"].ToJson()) == 1)
		{
			string text = jsonData["opcode"].ToString();
			string text2 = jsonData["channel_id"].ToString();
			string text3 = jsonData["customparams"].ToString();
			userToken = jsonData["data"]["token"].ToString();
			string text4 = jsonData["data"]["userid"].ToString();
			if (((IDictionary)jsonData["data"]).Contains((object)"type"))
			{
				loginType = jsonData["data"]["type"].ToString();
			}
			if (((IDictionary)jsonData["data"]).Contains((object)"certificate"))
			{
				aas_certificate = (int)jsonData["data"]["certificate"];
			}
			if (((IDictionary)jsonData["data"]).Contains((object)"aas"))
			{
				aas_aas = (int)jsonData["data"]["aas"];
			}
			if (((IDictionary)jsonData["data"]).Contains((object)"idcard"))
			{
				aas_idcard = jsonData["data"]["idcard"].ToString();
			}
			if (((IDictionary)jsonData["data"]).Contains((object)"cdate"))
			{
				long.TryParse(jsonData["data"]["cdate"].ToString(), out aas_cdate);
			}
			if (((IDictionary)jsonData["data"]).Contains((object)"create"))
			{
				long.TryParse(jsonData["data"]["create"].ToString(), out aas_create);
			}
			if (((IDictionary)jsonData["data"]).Contains((object)"isAdUser"))
			{
				aas_isAdUser = (int)jsonData["data"]["isAdUser"];
			}
			if (((IDictionary)jsonData["data"]).Contains((object)"isRealName"))
			{
				aas_isRealName = (int)jsonData["data"]["isRealName"];
			}
			if (((IDictionary)jsonData["data"]).Contains((object)"id_token"))
			{
				aas_id_token = jsonData["data"]["id_token"].ToString();
			}
			aas_userId = text4;
			JsonData jsonData2 = new JsonData();
			jsonData2["userip"] = "127.0.0.1";
			jsonData2["deviceid"] = GetDeviceID();
			jsonData2["isdebug"] = getCommonProperty("debug_mode", "0");
			jsonData2["channel_id"] = text2;
			jsonData2["opcode"] = text;
			jsonData2["token"] = userToken;
			jsonData2["oid"] = text4;
			jsonData2["sdkversion"] = getCommonProperty("sdk_version_name", "1.0");
			jsonData2["system"] = "UNITYPC";
			jsonData2["gamechannel"] = text2;
			jsonData2["app_key"] = getCommonProperty("app_key");
			if (text2 == "1000000002")
			{
				jsonData2["ecid"] = getCommonProperty("ecid", "0");
			}
			setCommonProperty("channel_id", text2);
			setCommonProperty("cmbi_channel_id", text2);
			string text5 = Encode_DES(jsonData2.ToJson(), "cyou-mrd");
			JsonData jsonData3 = new JsonData();
			jsonData3["validateInfo"] = text5;
			JsonData jsonData4 = new JsonData();
			jsonData4["state_code"] = "300";
			jsonData4["message"] = "pcloginsuccess";
			jsonData4["channel_id"] = text2;
			jsonData4["opcode"] = text;
			jsonData4["data"] = jsonData3.ToJson();
			jsonData4["customparams"] = text3;
			jsonData4["operators"] = getCommonProperty("ecid", "0") + "_";
			if (getCommonProperty("app_key") == "1616148119215")
			{
				jsonData4["userid"] = "741000000002" + text4;
			}
			if (getCommonProperty("app_key") == "1616148179190")
			{
				jsonData4["userid"] = "751000000002" + text4;
			}
			if (aas_certificate > 0 && aas_isRealName == 0)
			{
				loginResultJson = jsonData4.ToJson();
				OpenCertificationReal();
				return;
			}
			PDSDK.Instance.onLoginSuccess(jsonData4.ToJson());
			PrintGameEventLog(CMBI_SDK_LOGIN_SUCCESS_ID, "");
			PrintStartLog();
			PrintAdEventLog_login();
			AasRequest("start");
		}
		else
		{
			onLoginFailed("pcloginfailed");
		}
	}

	public static void onLoginFailed(string _1)
	{
		Debug.Log("pcsss onLoginFailed : " + _1);
		JsonData jsonData = new JsonData();
		jsonData["state_code"] = "301";
		jsonData["message"] = "pcloginfailed";
		jsonData["customparams"] = "";
		PDSDK.Instance.onLoginFailed(jsonData.ToJson());
	}

	public static void onLoginCancel(string _1)
	{
		Debug.Log("pcsss onLoginCancel : " + _1);
		JsonData jsonData = new JsonData();
		jsonData["state_code"] = "302";
		jsonData["message"] = "pclogincancel";
		jsonData["customparams"] = "";
		PDSDK.Instance.onLoginCancel(jsonData.ToJson());
	}

	public static void onCallWebviewSuccess(string _1)
	{
		Debug.Log("pcsss onCallWebviewSuccess : " + _1);
		JsonData jsonData = new JsonData();
		jsonData["state_code"] = "1600";
		jsonData["message"] = "onCallWebviewSuccess";
		JsonData jsonData2 = new JsonData();
		jsonData2["action"] = _webviewAction;
		jsonData2["res"] = _1;
		if (getCommonProperty("app_key") == hxsyAppkey)
		{
			jsonData["data"] = jsonData2;
		}
		else
		{
			jsonData["data"] = jsonData2.ToJson();
		}
		PDSDK.Instance.oncallWebViewSuccess(jsonData.ToJson());
	}

	public static void onCallWebviewCancel()
	{
		Debug.Log("pcsss onCallWebviewCancel ");
		JsonData jsonData = new JsonData();
		jsonData["state_code"] = "1602";
		jsonData["message"] = "onCallWebviewCancel";
		JsonData jsonData2 = new JsonData();
		jsonData2["action"] = _webviewAction;
		if (getCommonProperty("app_key") == hxsyAppkey)
		{
			jsonData["data"] = jsonData2;
		}
		else
		{
			jsonData["data"] = jsonData2.ToJson();
		}
		PDSDK.Instance.oncallWebViewCancel(jsonData.ToJson());
	}

	public static void onRnaSuccess(string _1)
	{
		Debug.Log("pcsss onRnaSuccess " + _1);
		try
		{
			JsonData jsonData = JsonMapper.ToObject(_1)[0];
			aas_idcard = jsonData["idcard"].ToString();
			if (((IDictionary)jsonData).Contains((object)"id_token"))
			{
				aas_id_token = jsonData["id_token"].ToString();
			}
			aas_isRealName = 1;
			if (loginResultJson != "")
			{
				PDSDK.Instance.onLoginSuccess(loginResultJson);
				PrintGameEventLog(CMBI_SDK_LOGIN_SUCCESS_ID, "");
				PrintStartLog();
				PrintAdEventLog_login();
				loginResultJson = "";
			}
		}
		catch
		{
			return;
		}
		AasRequest("start");
	}

	public static void onRnaCancel(string _1)
	{
		if (loginResultJson != "")
		{
			Login();
			loginResultJson = "";
		}
		AasRequest("heartbeat");
	}

	public static void onPcPaySuccess(string _1)
	{
		Debug.Log("pcsss onPcPaySuccess : " + _1);
		JsonData jsonData = new JsonData();
		jsonData["state_code"] = "100";
		jsonData["message"] = "onPcPaySuccess";
		PDSDK.Instance.onPaySuccess(jsonData.ToJson());
		PrintAdEventLog_purchase();
	}

	public static void onPcPayFailed(string _1)
	{
		Debug.Log("pcsss onPcPayFailed : " + _1);
		JsonData jsonData = new JsonData();
		jsonData["state_code"] = "101";
		jsonData["message"] = "onPcPayFailed";
		PDSDK.Instance.onPayFailed(jsonData.ToJson());
	}

	public static void onPcPayCancel(string _1)
	{
		Debug.Log("pcsss onPcPayCancel : " + _1);
		JsonData jsonData = new JsonData();
		jsonData["state_code"] = "102";
		jsonData["message"] = "onPcPayCancel";
		PDSDK.Instance.onPayCancel(jsonData.ToJson());
	}

	public static void onNoticeCenterStateSuccess(string _1, string _1)
	{
		Debug.Log("pcsss onNoticeCenterStateSuccess : " + _1);
		JsonData jsonData = new JsonData();
		jsonData["state_code"] = "1";
		jsonData["message"] = "onNoticeCenterStateSuccess";
		jsonData["notice_id"] = _1;
		jsonData["data"] = _1;
		PDSDK.Instance.onNoticeCenterStateSuccess(jsonData.ToJson());
	}

	public static void onNoticeCenterStateFailed(string _1, string _1)
	{
		Debug.Log("pcsss onNoticeCenterStateFailed : " + _1);
		JsonData jsonData = new JsonData();
		jsonData["state_code"] = "0";
		jsonData["message"] = "onNoticeCenterStateFailed";
		jsonData["notice_id"] = _1;
		jsonData["data"] = _1;
		PDSDK.Instance.onNoticeCenterStateFailed(jsonData.ToJson());
	}

	public static string Encode_DES(string _1, string _1)
	{
		DESCryptoServiceProvider dESCryptoServiceProvider = new DESCryptoServiceProvider();
		dESCryptoServiceProvider.Mode = CipherMode.ECB;
		byte[] bytes = Encoding.UTF8.GetBytes(_1);
		byte[] bytes2 = Encoding.UTF8.GetBytes(_1);
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, dESCryptoServiceProvider.CreateEncryptor(bytes, bytes), CryptoStreamMode.Write);
		cryptoStream.Write(bytes2, 0, bytes2.Length);
		cryptoStream.FlushFinalBlock();
		StringBuilder stringBuilder = new StringBuilder();
		byte[] array = memoryStream.ToArray();
		foreach (byte b in array)
		{
			stringBuilder.AppendFormat("{0:x2}", b);
		}
		return stringBuilder.ToString();
	}

	public static void OnLangueChangeSuccess(string _1)
	{
	}

	public static void OnLangueChangeFailed(string _1)
	{
	}

	public static string Encrypt_MD5(string _1)
	{
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		byte[] bytes = Encoding.Default.GetBytes(_1);
		byte[] array = mD5CryptoServiceProvider.ComputeHash(bytes);
		mD5CryptoServiceProvider.Clear();
		string text = "";
		for (int i = 0; i < array.Length; i++)
		{
			text += array[i].ToString("x").PadLeft(2, '0');
		}
		return text;
	}

	private static IEnumerator GET_SUPERME(string _1, string _1, string _1, string _1)
	{
		Debug.Log(_1);
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("data", _1);
		wWWForm.AddField("opcode", _1);
		wWWForm.AddField("channelid", _1);
		WWW www = new WWW(_1, wWWForm);
		yield return www;
		if (www.error != null)
		{
			Debug.Log("error is :" + www.error);
			yield break;
		}
		Debug.Log("request ok : " + www.text);
		testUserId = JsonMapper.ToObject(www.text)["data"]["userid"].ToString();
	}

	private static IEnumerator GET_WXORDER(string _1)
	{
		Debug.Log(_1);
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("app_id", getCommonProperty("app_key"));
		wWWForm.AddField("subject", _goodsName);
		wWWForm.AddField("body", _goodsName);
		wWWForm.AddField("total_fee", ((int)(_goodsPrice * 100.0)).ToString());
		wWWForm.AddField("pd_device_id", GetDeviceID());
		WWW www = new WWW(_1, wWWForm);
		yield return www;
		if (www.error != null)
		{
			Debug.Log("error is :" + www.error);
			JsonData jsonData = new JsonData();
			jsonData["message"] = "payFailed-wxorder";
			PDSDK.Instance.onGetPayHistoryFailed(jsonData.ToJson());
			yield break;
		}
		Debug.Log("request ok : " + www.text);
		JsonData jsonData2 = JsonMapper.ToObject(www.text);
		int num = (int)jsonData2["status"];
		JsonData jsonData3 = jsonData2["data"];
		if (num == 1)
		{
			string text = (string)jsonData3["totalFee"];
			string s = (string)jsonData3["subject"];
			string s2 = (string)jsonData3["codeUrl"];
			string text2 = (string)jsonData3["orderId"];
			OpenWebBrowser(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(WxQrcodeUrl + "&orderId=", text2), "&subject="), WWW.EscapeURL(s)), "&totalFee="), text), "&codeUrl="), WWW.EscapeURL(s2)), 456, 623);
		}
		else
		{
			JsonData jsonData4 = new JsonData();
			jsonData4["message"] = "payFailed-wxorder-status " + num;
			PDSDK.Instance.onGetPayHistoryFailed(jsonData4.ToJson());
		}
	}

	private static IEnumerator GET_CREATORDER(string _1)
	{
		Debug.Log(_1);
		JsonData jsonData = JsonMapper.ToObject(gameInfo);
		string userId = "";
		if (((IDictionary)jsonData).Contains((object)"GameUid"))
		{
			userId = (string)jsonData["GameUid"];
			if (testUserId != "")
			{
				userId = testUserId;
			}
		}
		string roleId = "";
		if (((IDictionary)jsonData).Contains((object)"RoleId"))
		{
			roleId = (string)jsonData["RoleId"];
		}
		string roleName = "";
		if (((IDictionary)jsonData).Contains((object)"GameName"))
		{
			roleName = (string)jsonData["GameName"];
		}
		string text = "";
		if (((IDictionary)jsonData).Contains((object)"PushInfo"))
		{
			text = (string)jsonData["PushInfo"];
		}
		string serverId = "";
		if (((IDictionary)jsonData).Contains((object)"ServerId"))
		{
			serverId = (string)jsonData["ServerId"];
		}
		string text2 = "";
		if (((IDictionary)jsonData).Contains((object)"ServerName"))
		{
			text2 = (string)jsonData["ServerName"];
		}
		JsonData jsonData2 = new JsonData();
		jsonData2["account_id"] = userId;
		jsonData2["user_id"] = userId;
		jsonData2["goods_id"] = _goodsId;
		jsonData2["goods_register_id"] = _goodsRegisterId;
		jsonData2["goods_number"] = _goodsNumber.ToString();
		jsonData2["goods_price"] = _goodsPrice.ToString();
		jsonData2["push_info"] = text;
		jsonData2["game_channel"] = getCommonProperty("cmbi_app_key");
		jsonData2["customparams"] = _customparams;
		jsonData2["role_id"] = roleId;
		jsonData2["group_id"] = serverId;
		jsonData2["role_name"] = roleName;
		jsonData2["group_name"] = text2;
		if (getCommonProperty("platform", "Zlongame") == "Zlongame")
		{
			JsonData jsonData3 = new JsonData();
			jsonData3["isRealName"] = aas_isRealName;
			jsonData3["idcard"] = aas_idcard;
			jsonData3["loginType"] = UserLoginType();
			jsonData3["isAdUser"] = aas_isAdUser;
			jsonData3["regDateTime"] = aas_create;
			jsonData2["ext"] = jsonData3;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("Content-Type", "application/json;charset=utf-8");
		dictionary.Add("debug", getCommonProperty("debug_mode", "0"));
		dictionary.Add("tag", "123456");
		dictionary.Add("app_key", getCommonProperty("app_key"));
		dictionary.Add("media_channel_id", getCommonProperty("cmbi_channel_id"));
		dictionary.Add("channel_id", getCommonProperty("channel_id"));
		if (getCommonProperty("channel_id") == "1000000002")
		{
			dictionary.Add("ecid", getCommonProperty("ecid"));
		}
		dictionary.Add("clientVersion", getCommonProperty("sdk_version_name", "1.0"));
		dictionary.Add("sign", "b694fd55b8107149");
		string s = jsonData2.ToJson();
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		WWW www = new WWW(_1, bytes, dictionary);
		yield return www;
		if (www.error != null)
		{
			Debug.Log("error is :" + www.error);
			JsonData jsonData4 = new JsonData();
			jsonData4["message"] = "payFailed-createorder";
			PDSDK.Instance.onGetPayHistoryFailed(jsonData4.ToJson());
			yield break;
		}
		Debug.Log("request ok : " + www.text);
		JsonData jsonData5 = JsonMapper.ToObject(www.text);
		if (((IDictionary)jsonData5).Contains((object)"code"))
		{
			string text3 = (string)jsonData5["code"];
			if (text3 == "5")
			{
				onPcPayFailed("");
				OpenAasTips(5, 0);
				yield break;
			}
			if (text3 == "6")
			{
				onPcPayFailed("");
				OpenAasTips(6, 0);
				yield break;
			}
		}
		string text4 = (string)jsonData5["order_id"];
		string text5 = (string)jsonData5["orderSign"];
		string text6 = "";
		if (((IDictionary)jsonData5).Contains((object)"orderSignString"))
		{
			text6 = (string)jsonData5["orderSignString"];
		}
		string value = Encrypt_MD5(Encrypt_MD5(userId + "|" + text4 + "|" + getCommonProperty("channel_id")).Substring(0, 10));
		if (text5.Equals(value))
		{
			if (getCommonProperty("pc_store") == "steam")
			{
				yield break;
			}
			if (getCommonProperty("pc_store") == "global")
			{
				JsonData jsonData6 = new JsonData();
				DateTime dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
				long num = (long)(DateTime.Now - dateTime).TotalMilliseconds;
				jsonData6["timestamp"] = num.ToString();
				jsonData6["appKey"] = getCommonProperty("app_key");
				jsonData6["productId"] = _goodsRegisterId;
				jsonData6["transactionId"] = text4;
				jsonData6["promotionId"] = getCommonProperty("channel_id");
				jsonData6["goodsId"] = _goodsId;
				jsonData6["propsName"] = _goodsName;
				jsonData6["price"] = _goodsPrice;
				jsonData6["customerId"] = userId;
				jsonData6["sign"] = text6;
				jsonData6["roleId"] = roleId;
				jsonData6["serverId"] = serverId;
				if (getCommonProperty("debug_mode", "0") == "0")
				{
					jsonData6["isdebug"] = false;
				}
				else
				{
					jsonData6["isdebug"] = true;
				}
				jsonData6["ecid"] = getCommonProperty("ecid");
				jsonData6["lang"] = SDKLanguage;
				jsonData6["pd_device_id"] = GetDeviceID();
				string text7 = jsonData6.ToJson();
				_ = string.Empty;
				byte[] bytes2 = Encoding.UTF8.GetBytes(text7);
				string text8;
				try
				{
					text8 = Convert.ToBase64String(bytes2);
				}
				catch
				{
					text8 = text7;
				}
				Debug.Log("encode :" + text8);
				string text9 = WWW.EscapeURL(text8);
				OpenWebBrowser(string.Concat(string.Concat(string.Concat(OrderPayGlobalUrl + "?data=", text9), "&r="), num.ToString()), 1000, 500);
			}
			else if (getCommonProperty("platform", "Zlongame") == "GameBeans")
			{
				string text10 = new JsonData
				{
					["order_id"] = text4,
					["currency"] = "",
					["goods_register_id"] = _goodsRegisterId,
					["goods_price"] = _goodsPrice,
					["user_id"] = userId,
					["role_id"] = roleId,
					["role_name"] = roleName,
					["group_id"] = serverId,
					["goods_id"] = _goodsId,
					["order_sign"] = text5,
					["order_sign_string"] = text6
				}.ToJson();
				_ = string.Empty;
				byte[] bytes3 = Encoding.UTF8.GetBytes(text10);
				string text11;
				try
				{
					text11 = Convert.ToBase64String(bytes3);
				}
				catch
				{
					text11 = text10;
				}
				Debug.Log("encode :" + text11);
				string text12 = WWW.EscapeURL(text11);
				OpenWebBrowser(string.Concat(OrderPayGamebeansUrl + "?data=", text12), 456, 478);
			}
			else if (getCommonProperty("platform", "Zlongame") == "Zlongame")
			{
				JsonData jsonData7 = new JsonData();
				DateTime dateTime2 = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
				long num2 = (long)(DateTime.Now - dateTime2).TotalMilliseconds;
				jsonData7["timestamp"] = num2.ToString();
				jsonData7["appKey"] = getCommonProperty("app_key");
				jsonData7["transactionId"] = text4;
				jsonData7["channelId"] = getCommonProperty("channel_id");
				if (getCommonProperty("channel_id") == "1000000002")
				{
					jsonData7["ecid"] = getCommonProperty("ecid");
				}
				jsonData7["subject"] = _goodsName;
				jsonData7["body"] = _goodsName;
				jsonData7["pd_device_id"] = GetDeviceID();
				jsonData7["total_fee"] = _goodsPrice;
				jsonData7["userId"] = userId;
				jsonData7["roleId"] = roleId;
				jsonData7["serverId"] = serverId;
				jsonData7["goodsId"] = _goodsId;
				string text13 = Encrypt_MD5(num2 + getCommonProperty("app_key") + text4 + getCommonProperty("channel_id") + userId + serverId + roleId + _goodsId + _goodsPrice.ToString("0.00"));
				jsonData7["sign"] = text13;
				string text14 = jsonData7.ToJson();
				_ = string.Empty;
				byte[] bytes4 = Encoding.UTF8.GetBytes(text14);
				string s2;
				try
				{
					s2 = Convert.ToBase64String(bytes4);
				}
				catch
				{
					s2 = text14;
				}
				string text15 = WWW.EscapeURL(s2);
				OpenWebBrowser(string.Concat(OrderPayUrl + "?data=", text15), 456, 478);
			}
			else
			{
				JsonData jsonData8 = new JsonData();
				jsonData8["message"] = "payFailed-createorder-sign";
				PDSDK.Instance.onGetPayHistoryFailed(jsonData8.ToJson());
			}
		}
		else
		{
			JsonData jsonData9 = new JsonData();
			jsonData9["message"] = "payFailed-createorder-sign";
			PDSDK.Instance.onGetPayHistoryFailed(jsonData9.ToJson());
		}
	}

	private static IEnumerator GET_PAYBACK(string _1)
	{
		Debug.Log(_1);
		JsonData jsonData = JsonMapper.ToObject(gameInfo);
		string text = "";
		if (((IDictionary)jsonData).Contains((object)"GameUid"))
		{
			text = (string)jsonData["GameUid"];
			if (testUserId != "")
			{
				text = testUserId;
			}
		}
		JsonData jsonData2 = new JsonData { ["user_id"] = text };
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "Content-Type", "application/json;charset=utf-8" },
			{
				"debug",
				getCommonProperty("debug_mode", "0")
			},
			{ "tag", "123456" },
			{
				"app_key",
				getCommonProperty("app_key")
			},
			{
				"media_channel_id",
				getCommonProperty("cmbi_channel_id")
			},
			{
				"channel_id",
				getCommonProperty("channel_id")
			}
		};
		if (getCommonProperty("channel_id") == "1000000002")
		{
			dictionary.Add("ecid", getCommonProperty("ecid"));
		}
		dictionary.Add("clientVersion", getCommonProperty("sdk_version_name", "1.0"));
		dictionary.Add("sign", "b694fd55b8107149");
		dictionary.Add("lang", SDKLanguage);
		string s = jsonData2.ToJson();
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		WWW www = new WWW(_1, bytes, dictionary);
		yield return www;
		if (www.error != null)
		{
			Debug.Log("error is :" + www.error);
			yield break;
		}
		Debug.Log("request ok : " + www.text);
		if ((int)JsonMapper.ToObject(www.text)["total"] > 0)
		{
			OpenWebBrowser(Platform_pay_payback_url, 918, 512, _1: false);
		}
	}

	private static IEnumerator GET_GOODSLIST(string _1)
	{
		Debug.Log(_1);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("debug", getCommonProperty("debug_mode", "0"));
		dictionary.Add("tag", "123456");
		dictionary.Add("app_key", getCommonProperty("app_key"));
		dictionary.Add("media_channel_id", getCommonProperty("cmbi_channel_id"));
		dictionary.Add("channel_id", getCommonProperty("channel_id"));
		if (getCommonProperty("channel_id") == "1000000002")
		{
			dictionary.Add("ecid", getCommonProperty("ecid"));
		}
		dictionary.Add("clientVersion", getCommonProperty("sdk_version_name", "1.0"));
		dictionary.Add("sign", Encrypt_MD5(getCommonProperty("app_key")).Substring(8, 16));
		WWW www = new WWW(_1, null, dictionary);
		yield return www;
		if (www.error != null)
		{
			Debug.Log("error is :" + www.error);
			JsonData jsonData = new JsonData();
			jsonData["message"] = "GetProductsListFailed";
			PDSDK.Instance.onGetProductsListFailed(jsonData.ToJson());
		}
		else
		{
			string text = new JsonData
			{
				["state_code"] = "800",
				["message"] = "",
				["data"] = www.text
			}.ToJson();
			PDSDK.Instance.onGetProductsListSuccess(text);
		}
	}

	private static IEnumerator GET_NEWVERSION(string _1)
	{
		Debug.Log(_1);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("debug", getCommonProperty("debug_mode", "0"));
		dictionary.Add("tag", "123456");
		dictionary.Add("app_key", getCommonProperty("app_key"));
		dictionary.Add("media_channel_id", getCommonProperty("cmbi_channel_id"));
		dictionary.Add("channel_id", getCommonProperty("channel_id"));
		if (getCommonProperty("channel_id") == "1000000002")
		{
			dictionary.Add("ecid", getCommonProperty("ecid"));
		}
		dictionary.Add("clientVersion", getCommonProperty("sdk_version_name", "1.0"));
		dictionary.Add("sign", Encrypt_MD5(getCommonProperty("app_key") + "app_version=" + getCommonProperty("version_name", "1.0.0")).Substring(8, 16));
		WWW www = new WWW(_1 + "?app_version=" + getCommonProperty("version_name", "1.0.0"), null, dictionary);
		yield return www;
		if (www.error != null)
		{
			Debug.Log("error is :" + www.error);
			yield break;
		}
		Debug.Log("request ok : " + www.text);
		JsonData jsonData = JsonMapper.ToObject(www.text);
		if ((int)jsonData["update_level"] >= 1)
		{
			OpenWebBrowser((string)jsonData["download_url"], 1136, 640);
			webViewEnable = 0;
		}
	}

	private static IEnumerator GET_NOTICECENTER(string _1, string _1)
	{
		Debug.Log(_1);
		JsonData jsonData = JsonMapper.ToObject(gameInfo);
		string text = "";
		if (((IDictionary)jsonData).Contains((object)"GameUid"))
		{
			text = (string)jsonData["GameUid"];
			if (testUserId != "")
			{
				text = testUserId;
			}
		}
		string text2 = "";
		if (((IDictionary)jsonData).Contains((object)"RoleId"))
		{
			text2 = (string)jsonData["RoleId"];
		}
		string text3 = "";
		if (((IDictionary)jsonData).Contains((object)"RoleLevel"))
		{
			text3 = (string)jsonData["RoleLevel"];
		}
		string text4 = "";
		if (((IDictionary)jsonData).Contains((object)"ServerId"))
		{
			text4 = (string)jsonData["ServerId"];
		}
		int num = 0;
		if (((IDictionary)jsonData).Contains((object)"VipLevel"))
		{
			num = (int)jsonData["VipLevel"];
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("Content-Type", "application/json;charset=utf-8");
		dictionary.Add("debug", getCommonProperty("debug_mode", "0"));
		dictionary.Add("tag", "123456");
		dictionary.Add("app_key", getCommonProperty("app_key"));
		dictionary.Add("media_channel_id", getCommonProperty("cmbi_channel_id"));
		dictionary.Add("channel_id", getCommonProperty("channel_id"));
		if (getCommonProperty("channel_id") == "1000000002")
		{
			dictionary.Add("ecid", getCommonProperty("ecid"));
		}
		dictionary.Add("clientVersion", getCommonProperty("sdk_version_name", "1.0"));
		dictionary.Add("sign", Encrypt_MD5(getCommonProperty("app_key") + "app_version=" + getCommonProperty("version_name", "1.0.0")).Substring(8, 16));
		string s = new JsonData
		{
			["appKey"] = getCommonProperty("app_key"),
			["userId"] = text,
			["roleId"] = text2,
			["serverId"] = text4,
			["vip"] = num,
			["level"] = text3,
			["nodeId"] = _1
		}.ToJson();
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		WWW www = new WWW(_1, bytes, dictionary);
		yield return www;
		if (www.error != null)
		{
			Debug.Log("error is :" + www.error);
			onNoticeCenterStateFailed(_1, "");
			yield break;
		}
		Debug.Log("request ok : " + www.text);
		JsonData jsonData2 = JsonMapper.ToObject(www.text);
		int num2 = (int)jsonData2["code"];
		_ = (string)jsonData2["msg"];
		string text5 = jsonData2["data"].ToJson();
		if (num2 == 0)
		{
			onNoticeCenterStateSuccess(_1, text5);
		}
		else
		{
			onNoticeCenterStateFailed(_1, "");
		}
	}

	private static IEnumerator ASS_REQUEST(string _1, string _1)
	{
		Debug.Log(_1);
		string text = new JsonData
		{
			["appKey"] = getCommonProperty("app_key"),
			["deviceId"] = GetDeviceID(),
			["channelId"] = getCommonProperty("channel_id"),
			["ecid"] = getCommonProperty("ecid"),
			["userId"] = aas_userId,
			["type"] = _1,
			["isRealName"] = aas_isRealName,
			["idcard"] = aas_idcard,
			["isAdUser"] = aas_isAdUser,
			["regDateTime"] = aas_create,
			["loginType"] = UserLoginType(),
			["id_token"] = aas_id_token
		}.ToJson();
		Debug.Log(text);
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("Content-Type", "application/json;charset=utf-8");
		WWW www = new WWW(_1, bytes, dictionary);
		yield return www;
		if (www.error != null)
		{
			Debug.Log("error is :" + www.error);
			yield break;
		}
		Debug.Log("request ok : " + www.text);
		JsonData jsonData = JsonMapper.ToObject(www.text);
		if ((int)jsonData["code"] == 0)
		{
			int num = (int)jsonData["polling"];
			if (_1 != "end")
			{
				aas_polling = num;
			}
			lastAASTicks = DateTime.Now.Ticks;
			int num2 = (int)jsonData["playStatus"];
			int num3 = (int)jsonData["remainTime"];
			if (num3 > 0)
			{
				num3 /= 60000;
			}
			OpenAasTips(num2, num3 + 1);
		}
	}

	public static void Update()
	{
		if (aas_polling > 0)
		{
			long ticks = DateTime.Now.Ticks;
			if (ticks > lastAASTicks + aas_polling * 10000)
			{
				lastAASTicks = ticks;
				AasRequest("heartbeat");
			}
		}
		PrintAdEventLog_online();
	}

	private static string decode(string _1, byte _1)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(_1);
		for (int i = 0; i < bytes.Length; i++)
		{
			bytes[i] ^= _1;
		}
		return Encoding.UTF8.GetString(bytes);
	}

	private static string DefaultCallbackMessage(string _1, string _1)
	{
		return new JsonData
		{
			["code"] = _1,
			["message"] = _1
		}.ToJson();
	}
}
