using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoginScene : WMBaseScene
{
	public CanvasGroup StartBtnCanvas;

	public Text TextVersion;

	public Button btnSwitch;

	public Button btnUsercenter;

	public Button btnUserCompact;

	public Button btnService;

	public Button btnBHMT;

	public Button btnFacebook;

	public RedPointCtrl rpUsercenter;

	public GameObject Tip;

	public CanvasGroup Right;

	public CanvasGroup UP;

	public CanvasGroup Down;

	public GameObject Logo;

	public GameObject Bg;

	public Transform BgParent;

	public CanvasGroup[] BgArr;

	public Image ShowMask;

	public GameObject AgeIcon;

	public GameObject LineLeft;

	public GameObject LineRight;

	public TextMeshProUGUI CopyrightInfo;

	private bool _showed;

	private bool _click;

	private LoadingCircle _loading;

	private int _loadEndTime;

	private Vector2 _canvasSize;

	private SceneTimeType _timeSlotType;

	private Coroutine _tick;

	private static LoginScene _inst;

	public const string isReadPrivacyPolicyKey = "isReadPrivacyPolicy";

	public const string NoticeCookiePrefix = "NoticeId_";

	private bool _isFade;

	private static bool disableCompactBtn = false;

	private string _payUUID;

	private static Coroutine _waitingCoroutine = null;

	private static List<int> timeArr = new List<int>();

	public Dropdown Dropdown;

	public Text StartText;

	private List<Language> _cannotChoooseLanguageList = new List<Language>
	{
		Language.en,
		Language.cn_main
	};

	public bool isTick;

	public static LoginScene inst
	{
		[CompilerGenerated]
		get
		{
			return _inst;
		}
	}

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(Logo.GetComponent<RawImage>(), "Textures/NewLoading/ui-dl-logo.png");
		if (WMClientLanguage.CurrentLanguage != Language.cn)
		{
			AgeIcon.SetActive(value: false);
		}
		if (WMClientLanguage.CurrentLanguage == Language.en)
		{
			LineLeft.SetActive(value: false);
			LineRight.SetActive(value: false);
		}
		InitOptions();
		_inst = this;
	}

	private void OnDestroy()
	{
		if ((object)_loading != null)
		{
			_loading.Destroy();
		}
		_inst = null;
	}

	private void Start()
	{
		NeteaseLog.SendLoginUIMessage();
		RefreshSDKBtns();
		GameAudioManger.InitCreate();
		try
		{
			GameAudioManger.Inst.AddBasePath();
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
		GameAudioManger.Inst.PlayBGM("story_bgm_005");
		_timeSlotType = SelectBg();
		ShowBg(_timeSlotType).gameObject.SetActive(value: true);
		if (_tick == null)
		{
			_tick = StartCoroutine(Tick());
		}
		BgParent.transform.localScale = new Vector3(1.05f, 1.05f, 1f);
		StartBtnCanvas.alpha = 0f;
		Logo.GetComponent<CanvasGroup>().alpha = 0f;
		ShowMask.transform.GetComponent<CanvasGroup>().alpha = 1f;
		Sequence s = DOTween.Sequence();
		HideAllBtn();
		s.Append(ShowMask.transform.GetComponent<CanvasGroup>().DOFade(0f, 1.5f)).SetEase(Ease.InOutQuad);
		s.Join(BgParent.transform.DOScale(Vector3.one, 1.5f));
		s.Append(Logo.GetComponent<CanvasGroup>().DOFade(1f, 0.5f)).OnUpdate(() =>
		{
			float alpha = Logo.GetComponent<CanvasGroup>().alpha;
			if ((double)alpha > 0.2 && (double)alpha < 0.5)
			{
				GameAudioManger.Inst.PlayVoice(int.Parse(Cookie.GetPublic("AudioCardId", "1001")), "1", null);
			}
		});
		s.Append(Logo.GetComponent<CanvasGroup>().DOFade(1f, 0.5f)).OnComplete(() =>
		{
			ShowAllBtn();
		});
		Tweener t = StartBtnCanvas.DOFade(1f, 1f).SetEase(Ease.InOutQuad).OnComplete(() =>
		{
			_showed = true;
			CheckShowPrivacyPolicy(LoginFirst);
		});
		s.Append(t);
		if (GameCtrl.IsTestModel())
		{
			FPSText.Show();
		}
		SkillStatusInfoCache.inst.Clear();
		SkillInfoManager.inst.Clear();
		SkinInfoCache.inst.Clear();
		CardEliteStaticInfoCache.inst.Clear();
		if (WMUtilPlatform.IsEditor || LoginHelper.IsCN())
		{
			CopyrightInfo.text = LogicCache.GetDicByKey("copyrightInfo", LogicCache.DicCommonConfig).get_Item("value") + " ";
			RichTextClick.Init(CopyrightInfo).DisposeRichText();
			TextMeshProUGUI copyrightInfo = CopyrightInfo;
			copyrightInfo.text = copyrightInfo.text + LogicCache.DicCommonConfig.get_Item("operational_self_numbering").get_Item("value") + " ";
			string text = Startup.buildConfig.version + "." + Startup.versionConfig.loadedDllVersion;
			int bundleVer = Startup.versionConfig.bundleVer;
			int staticLibVersion = Startup.versionConfig.staticLibVersion;
			CopyrightInfo.text += text;
			TextMeshProUGUI copyrightInfo2 = CopyrightInfo;
			copyrightInfo2.text = copyrightInfo2.text + "  r" + staticLibVersion;
			if (bundleVer != 0)
			{
				TextMeshProUGUI copyrightInfo3 = CopyrightInfo;
				copyrightInfo3.text = copyrightInfo3.text + "." + bundleVer;
			}
		}
	}

	public void CheckShowPrivacyPolicy(Action action)
	{
		if (Startup.buildConfig.productId.Equals("wmsdk_cn_juliang") || (WMUtilPlatform.IsEditor && LoginBase.loginScript == LoginScript.LoginChinese))
		{
			ShowPrivacyPolicy(action);
		}
		else
		{
			action?.Invoke();
		}
	}

	private void ShowPrivacyPolicy(Action action)
	{
		bool flag = bool.Parse(Cookie.GetPublic("isReadPrivacyPolicy", "false"));
		Debug.LogError("isReadPrivacyPolicy:" + flag);
		if (flag)
		{
			action?.Invoke();
			return;
		}
		TraditionalChineseLoginSceneCtrl.inst.gameObject.SetActive(value: true);
		TraditionalChineseLoginSceneCtrl.inst.HideAll();
		TraditionalChineseLoginSceneCtrl.inst.Bg.SetActive(value: false);
		ServiceAgreementDailogCtrl.GetDialog(HotBehaviour.LANG("2014"), TraditionalChineseLoginSceneCtrl.PrivacyPolicyText, (bool isReadOver) =>
		{
			Cookie.SetPublic("isReadPrivacyPolicy", "true");
			TraditionalChineseLoginSceneCtrl.inst.Bg.SetActive(value: true);
			action?.Invoke();
		}, isShowForm: false, isContentUser: true);
	}

	private void LoginFirst()
	{
		string text = Cookie.GetPublic("LoginType", string.Empty);
		LoginScript loginScript = LoginBase.loginScript;
		bool flag = string.IsNullOrEmpty(text);
		if (!flag || (flag && loginScript != LoginScript.LoginChinese && loginScript != LoginScript.LoginOrigin_CN_IOS))
		{
			AutoLogin(LoginBase.inst.isSwitch, text);
		}
		else
		{
			OnSelectLogin();
		}
	}

	public void CheckNoticeChange()
	{
		string[] value = new string[1] { "NOTICE_MAIN" };
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("types", (object)value);
		dictionary.set_Item("productId", (object)Startup.buildConfig.productId);
		RpcHttpClient.inst.RpcHttpWait("logon.logic_notice_netease.on_getList", dictionary, (object rst) =>
		{
			List<object> list = rst as List<object>;
			for (int i = 0; i < list.Count; i++)
			{
				Dictionary<string, object> dictionary2 = list.get_Item(i) as Dictionary<string, object>;
				if (!(dictionary2.get_Item("type").ToString() == "NOTICE_IMAGE_URL") && Cookie.GetPublic("NoticeId_" + dictionary2.get_Item("id").ToString(), "-1") == "-1")
				{
					OnClickGameNotice();
					break;
				}
			}
		}, (string err) =>
		{
			Debug.LogError("LoginScene.CheckNoticeChange error:" + err);
			AlertManager.ShowModalWithOnlyOk(HotBehaviour.LANG("715"), () =>
			{
				CheckNoticeChange();
			}, HotBehaviour.LANG("76"));
		}, () =>
		{
			AlertManager.ShowModalWithOnlyOk(HotBehaviour.LANG("715"), () =>
			{
				CheckNoticeChange();
			}, HotBehaviour.LANG("76"));
		});
	}

	private void HideSDKBtns()
	{
		btnUserCompact.gameObject.SetActive(value: false);
		btnBHMT.gameObject.SetActive(value: false);
		btnFacebook.gameObject.SetActive(value: false);
		btnService.gameObject.SetActive(value: false);
	}

	public void RefreshSDKBtns()
	{
		HideSDKBtns();
		btnSwitch.gameObject.SetActive(WMUtilPlatform.IsEditor);
	}

	private void InitDropdownUI()
	{
		List<string> list = new List<string>();
		for (Language language = Language.cn; language < Language.End; language++)
		{
			list.Add(language.ToString());
		}
	}

	private void OnSelectLanguage(int index)
	{
		if (index != (int)WMClientLanguage.CurrentLanguage)
		{
			WMClientLanguage.ChangeLanguage((Language)index);
			string languageFlag = WMClientLanguage.CurrentLanguage.ToString();
			WMLanguageJsonManager.Init(languageFlag, StaticJsonManager.GetTableData("t_language_client"));
			LogicCache.Init();
		}
	}

	public override void Update()
	{
	}

	private void GetLastLoginUser(WMCallBackVoid wMCallBackVoid)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("appId", (object)WMSDK.appId);
		dictionary.set_Item("deviceId", (object)WMUtilDeviceId.Get());
		Dictionary<string, string> loginInfo = new Dictionary<string, string>();
		WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_login.getLastLoginUser", dictionary, (string errmsg, object objRst) =>
		{
			Dictionary<string, object> dictionary2 = objRst as Dictionary<string, object>;
			Dictionary<string, object> dictionary3 = dictionary2.get_Item("dicUserRecords") as Dictionary<string, object>;
			List<object> list = dictionary2.get_Item("usernameRecords") as List<object>;
			if (list.Count != 0)
			{
				string text = list.get_Item(0).ToString();
				string input = dictionary3.get_Item(text).ToString();
				string pattern = "^[a-zA-Z0-9_+&*-]+(?:\\.[a-zA-Z0-9_+&*-]+)*@(?:[a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,7}$";
				Regex regex = new Regex(pattern);
				LoginType loginType = ((!regex.IsMatch(text)) ? LoginType.Phone : LoginType.Email);
				loginInfo.set_Item("Username", text);
				loginInfo.set_Item("Nickname3rd", WMUtilEncrypt.WMDecrypt(input));
				loginInfo.set_Item("ext", string.Empty);
				Cookie.SetPublic(loginType.ToString(), WMJson.Serialize(loginInfo));
				wMCallBackVoid?.Invoke();
			}
		});
	}

	private void AutoLogin(bool isSwitch, string loginTypeInfo)
	{
		if (!string.IsNullOrEmpty(loginTypeInfo))
		{
			LoginType logintype = (LoginType)Enum.Parse(typeof(LoginType), loginTypeInfo);
			if (logintype == LoginType.Email || logintype == LoginType.Phone)
			{
				GetLastLoginUser(() =>
				{
					AutoLogon(loginTypeInfo, logintype);
				});
			}
			else
			{
				AutoLogon(loginTypeInfo, logintype);
			}
		}
		else if (!isSwitch)
		{
			DoLogin(isSwitch: false, LoginType.Guest);
		}
		OnSelectLogin();
	}

	public void AutoLogon(string loginTypeInfo, LoginType logintype)
	{
		string text = Cookie.GetPublic(loginTypeInfo, string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			Dictionary<string, object> dictionary = WMJson.Deserialize(text) as Dictionary<string, object>;
			string value = dictionary.get_Item("Username").ToString();
			string nickName3rd = dictionary.get_Item("Nickname3rd").ToString();
			string text2 = dictionary.get_Item("ext").ToString();
			if (logintype == LoginType.Email || logintype == LoginType.Phone)
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2.set_Item("appId", (object)WMSDK.appId);
				dictionary2.set_Item("deviceId", (object)WMUtilDeviceId.Get());
				dictionary2.set_Item("username", (object)value);
				dictionary2.set_Item("password", (object)nickName3rd);
				dictionary2.set_Item("isDebugQuickNew", (object)0);
				string uuid = AlertManager.ShowLoading();
				WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_login.ajaxLogin", dictionary2, (string err, object objRst) =>
				{
					AlertManager.HideLoading(uuid);
					if (!string.IsNullOrEmpty(err))
					{
						AlertManager.ShowMini("Login01:" + err);
					}
					else
					{
						Dictionary<string, object> dictionary3 = objRst as Dictionary<string, object>;
						string text3 = dictionary3.get_Item("username").ToString();
						string ext = (TraditionalChineseLoginSceneCtrl.deleteTime = dictionary3.get_Item("deleteTime").ToString());
						LoginBase.inst.loginType = logintype;
						LoginBase.inst.Logon3rdCompeleted(text3, nickName3rd, ext);
						TraditionalChineseLoginSceneCtrl.inst.lastLoginMail = text3;
					}
				});
			}
			else if (logintype != LoginType.None)
			{
				DoLogin(isSwitch: false, logintype);
			}
		}
		else
		{
			DoLogin(isSwitch: false, LoginType.Guest);
		}
	}

	public void DoLogin(bool isSwitch = false, LoginType loginType = LoginType.None)
	{
		LoginBase.inst.LoginBaseWaitUUID = AlertManager.ShowLoading();
		LoginBase.inst.Logon(isReEnter: false, isSwitch, Logon3rdSuccessCallBack, Logon3rdFailedCallBack, Logon3rdCancelCallBack, loginType);
	}

	private void Logon3rdSuccessCallBack(LoginSuccussData data)
	{
		string err = ((!string.IsNullOrEmpty(data.maintainTips)) ? data.maintainTips : string.Empty);
		DoLoginOtherCallBack(err);
	}

	private void Logon3rdFailedCallBack(string err)
	{
		DoLoginOtherCallBack(err);
	}

	private void Logon3rdCancelCallBack()
	{
		LoginBase.inst.LogOut3rd();
	}

	public void OnSelectLogin()
	{
		if (LoginBase.loginScript != LoginScript.LoginQooApp)
		{
			LoginBase.inst.isSwitch = false;
		}
		switch (LoginBase.loginScript)
		{
		case LoginScript.LoginWMSDK:
			if (WMSDK.lastLoginRst != null && !WMSDK.lastLoginRst.needCheckRealname)
			{
				CheckHotFixAndServerStatus();
			}
			else
			{
				DoLogin(LoginBase.inst.isSwitch);
			}
			break;
		case LoginScript.LoginOversea:
		case LoginScript.LoginOrigin_HMT_IOS:
		case LoginScript.LoginOverseaPC:
		case LoginScript.LoginChinese:
		case LoginScript.LoginOrigin_CN_IOS:
			TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLogin);
			ContentLoginCtrl.Init();
			TraditionalChineseLoginSceneCtrl.inst.LoginCallBack(() =>
			{
				DoLogin(LoginBase.inst.isSwitch, TraditionalChineseLoginSceneCtrl.inst.loginType);
			});
			break;
		case LoginScript.LoginQooApp:
			if (LoginBase.inst.isSwitch)
			{
				DoLogin(LoginBase.inst.isSwitch, LoginType.Qoo);
			}
			break;
		case LoginScript.LoginBilibili_CN:
			DoLogin(LoginBase.inst.isSwitch, LoginType.Bilibili);
			break;
		default:
			DoLogin(LoginBase.inst.isSwitch);
			break;
		}
	}

	private void CheckisLogon3rd()
	{
		if (LoginBase.inst.isLogon3rd)
		{
			TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLoadSucceed);
			return;
		}
		TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLogin);
		ContentLoginCtrl.Init();
		TraditionalChineseLoginSceneCtrl.inst.LoginCallBack(() =>
		{
			DoLogin(isSwitch: false, TraditionalChineseLoginSceneCtrl.inst.loginType);
		});
	}

	private void DoLoginOtherCallBack(string err)
	{
		if (LoginBase.inst.LoginBaseWaitUUID != null)
		{
			AlertManager.HideLoading(LoginBase.inst.LoginBaseWaitUUID);
		}
		if (err != string.Empty)
		{
			if (!err.StartsWith("ERROR_VERSION") && !err.StartsWith("BLACK_LIST") && !err.StartsWith("MAINTANCE"))
			{
				if (err.StartsWith("ANTIADDICTION"))
				{
					AlertManager.ShowAntiAddiction(err.Substring("ANTIADDICTION".Length));
				}
				else
				{
					AlertManager.Show(err);
				}
			}
			return;
		}
		switch (LoginBase.loginScript)
		{
		case LoginScript.LoginWMSDK:
			if (WMSDK.lastLoginRst != null && !WMSDK.lastLoginRst.needCheckRealname)
			{
				CheckHotFixAndServerStatus();
			}
			else
			{
				LoginFirst();
			}
			break;
		case LoginScript.LoginOversea:
		case LoginScript.LoginOrigin_HMT_IOS:
		case LoginScript.LoginQooApp:
		case LoginScript.LoginOverseaPC:
		case LoginScript.LoginChinese:
		case LoginScript.LoginOrigin_CN_IOS:
			if (LoginBase.inst.lastLoginRst != null && LoginBase.inst.isLogon3rd)
			{
				CheckHotFixAndServerStatus();
				break;
			}
			TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLogin);
			ContentLoginCtrl.Init();
			TraditionalChineseLoginSceneCtrl.inst.LoginCallBack(() =>
			{
				DoLogin(isSwitch: false, TraditionalChineseLoginSceneCtrl.inst.loginType);
			});
			break;
		default:
			CheckHotFixAndServerStatus();
			break;
		}
	}

	public void OnClickEnterGame()
	{
		if (LoginBase.inst.isLogon3rd)
		{
			LoginBase.inst.Logon3rdSuccess(Logon3rdSuccessCallBack, Logon3rdFailedCallBack);
			return;
		}
		switch (LoginBase.loginScript)
		{
		case LoginScript.LoginWMSDK:
			if (WMSDK.lastLoginRst != null && WMSDK.lastLoginRst.needCheckRealname)
			{
				LoginFirst();
			}
			break;
		case LoginScript.LoginOversea:
		case LoginScript.LoginOrigin_HMT_IOS:
		case LoginScript.LoginOverseaPC:
		case LoginScript.LoginChinese:
		case LoginScript.LoginOrigin_CN_IOS:
			TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLogin);
			ContentLoginCtrl.Init();
			TraditionalChineseLoginSceneCtrl.inst.LoginCallBack(() =>
			{
				DoLogin(LoginBase.inst.isSwitch, TraditionalChineseLoginSceneCtrl.inst.loginType);
			});
			break;
		case LoginScript.LoginQooApp:
			DoLogin(isSwitch: false, LoginType.Guest);
			break;
		case LoginScript.LoginBilibili_CN:
			DoLogin(isSwitch: false, LoginType.Bilibili);
			break;
		case LoginScript.LoginNetease:
		case LoginScript.LoginMG:
			break;
		}
	}

	private void CheckHotFixAndServerStatus()
	{
		if (Startup.EnableNewVerCfgModel())
		{
			WMHttpClient.GetInstance().wwwPostWait(Startup.buildConfig.versionAddresses[0], null, (string rstText, int rstSize) =>
			{
				Dictionary<string, object> dictionary = WMJson.Deserialize(rstText) as Dictionary<string, object>;
				Dictionary<string, object> dic = dictionary.get_Item("updateConf") as Dictionary<string, object>;
				if (!Startup.JudgeForceUpdate(dic))
				{
					DeviceInfo deviceInfo = WMUtils.DeviceInfo;
					string deviceId = deviceInfo.deviceId;
					bool flag = false;
					string text = dictionary.get_Item("hotFixDeviceList").ToString();
					int num = int.Parse(dictionary.get_Item("isPrepareOpen").ToString());
					if (text != null && text != string.Empty && text.Contains(deviceId) && num == 1)
					{
						flag = true;
					}
					Dictionary<string, object> dictionary2 = null;
					dictionary2 = ((!flag) ? (dictionary.get_Item("hotConf") as Dictionary<string, object>) : (dictionary.get_Item("prepareHotInfo") as Dictionary<string, object>));
					Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
					if (dictionary2.ContainsKey(WMUtilPlatform.GetCurHotFixPlatformStr()))
					{
						dictionary3 = dictionary2.get_Item(WMUtilPlatform.GetCurHotFixPlatformStr()) as Dictionary<string, object>;
					}
					int num2 = (dictionary3.ContainsKey("dllVersion") ? int.Parse(dictionary3.get_Item("dllVersion").ToString()) : 0);
					int num3 = (dictionary3.ContainsKey("bundleVer") ? int.Parse(dictionary3.get_Item("bundleVer").ToString()) : 0);
					if (WMHotDefine.IsHot && num2 != 0 && Startup.versionConfig.loadedDllVersion != num2)
					{
						HotApp.ShowForceHotFixAlert();
					}
					else
					{
						int num4 = int.Parse(dictionary.get_Item("staticLibVersion").ToString());
						if (flag && dictionary.ContainsKey("prepareLibVersion"))
						{
							int num5 = int.Parse(dictionary.get_Item("prepareLibVersion").ToString());
							if (num5 != 0)
							{
								num4 = num5;
							}
						}
						if (Startup.versionConfig.staticLibVersion != num4)
						{
							HotApp.ShowForceHotFixAlert();
						}
						else
						{
							if (!WMUtilPlatform.IsEditor)
							{
								if (num3 != 0 && Startup.versionConfig.bundleVer != num3)
								{
									HotApp.ShowForceHotFixAlert();
									return;
								}
							}
							else if (WMHotDefine.IsHot && num3 != 0 && Startup.versionConfig.bundleVer != num3)
							{
								HotApp.ShowForceHotFixAlert();
								return;
							}
							bool flag2 = false;
							if (dictionary.ContainsKey("whiteList"))
							{
								List<string> list = new List<string>(dictionary.get_Item("whiteList").ToString().Split(';'));
								flag2 = list.Contains(NeteaseValideInfo.inst.username);
								NeteaseValideInfo.inst.isWhiteAccount = flag2;
							}
							if (!flag2 && dictionary.ContainsKey("state") && dictionary.get_Item("state").ToString().Equals("FIXING"))
							{
								string content = ((!dictionary.ContainsKey("fixingNotes") || string.IsNullOrEmpty(dictionary.get_Item("fixingNotes").ToString())) ? WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.serverMaintenance) : dictionary.get_Item("fixingNotes").ToString());
								NoticeTipSceneCtrl.GetDialog(content);
							}
							else
							{
								DoEnterGame();
							}
						}
					}
				}
			}, (string errmsg) =>
			{
				string msg = HotBehaviour.LANG("629");
				AlertManager.ShowMini(msg);
				Debug.LogError("进入游戏时请求版本信息失败，错误信息：" + errmsg);
			});
		}
		else
		{
			DoEnterGame();
		}
	}

	private void DoEnterGame()
	{
		if (_loading != null || _isFade)
		{
			Debug.LogWarning("LoadingCircle已经有一个了！");
			return;
		}
		Sequence s = DOTween.Sequence();
		HideAllBtn();
		Logo.SetActive(value: false);
		ShowMask.color = new Color(255f, 255f, 255f);
		s.Append(BgParent.transform.DOScale(new Vector3(1.1f, 1.1f, 1f), 0.5f));
		s.Join(ShowMask.transform.GetComponent<CanvasGroup>().DOFade(1f, 0.5f)).OnComplete(() =>
		{
			_isFade = true;
			_loading = LoadingCircle.Show();
			_loading.InitNextBaseProgress(1f);
			CanvasGroup canvasGroup = WMUtils.RequireComponent<CanvasGroup>(gameObject);
			canvasGroup.alpha = 1f;
			canvasGroup.DOFade(0f, 1f).OnComplete(() =>
			{
				_loading.SetProgress(0.05f);
				LoginSuccussData lastLoginRst = LoginBase.inst.lastLoginRst;
				InitTcpRpcClient(lastLoginRst.ip, lastLoginRst.port, string.Empty);
			});
		});
	}

	private void InitTcpRpcClient(string ip, int port, string optIp = "", int optPort = 0)
	{
		RpcClient.inst.CreateTcpClient(ip, port, WMClientLanguage.CurrentLanguage.ToString(), (string realIp, object realPortObj) =>
		{
			_loading.SetProgress(0.6f);
			Debug.Log("TcpClient CreateTcpClient OK");
			LoginBase.inst.lastLoginRst.ip = realIp;
			LoginBase.inst.lastLoginRst.port = (int)realPortObj;
			RpcClient.inst.SetupUid(LoginBase.inst.lastLoginRst.uid, LoginBase.inst.lastLoginRst.token, LoginBase.inst.lastLoginRst.checkInterval, LoginBase.inst.lastLoginRst.checkTimeout, LoginBase.inst.lastLoginRst.timeZoneOffset);
			LocalPlayer.inst.EnterGame(LoginBase.inst.lastLoginRst, _loading);
		}, (string err) =>
		{
		}, optIp, optPort);
	}

	private void StopEnterLoading(string errmsg)
	{
		Debug.LogError(errmsg);
		AlertManager.Show(errmsg);
		_loading.Destroy();
		CanvasGroup canvasGroup = WMUtils.RequireComponent<CanvasGroup>(gameObject);
		canvasGroup.alpha = 1f;
	}

	public void OnClickUserCenter()
	{
		switch (LoginBase.loginScript)
		{
		case LoginScript.LoginLocal:
			break;
		case LoginScript.LoginWMSDK:
			WMSDKLoginFloatWindow.Show();
			break;
		case LoginScript.LoginOversea:
		case LoginScript.LoginOrigin_HMT_IOS:
		case LoginScript.LoginOverseaPC:
		case LoginScript.LoginChinese:
		case LoginScript.LoginOrigin_CN_IOS:
			CheckisLogon3rd();
			break;
		case LoginScript.LoginQooApp:
			if (LoginBase.inst.isLogon3rd)
			{
				LoginBase.inst.LogOut3rd();
			}
			DoLogin(isSwitch: false, LoginType.Qoo);
			break;
		case LoginScript.LoginBilibili_CN:
			if (LoginBase.inst.isLogon3rd)
			{
				LoginBase.inst.LogOut3rd();
			}
			break;
		case LoginScript.LoginNetease:
		case LoginScript.LoginMG:
			break;
		}
	}

	public void OnClickShowCompactView()
	{
		Debug.LogWarning("暂无用户协议");
	}

	private IEnumerator WaitForCheckOrderTimeOut()
	{
		_payUUID = AlertManager.ShowLoading();
		yield return new WaitForSeconds(10f);
		AlertManager.HideLoading(_payUUID);
	}

	public void CloseCoroutine()
	{
		if (_waitingCoroutine != null)
		{
			StopCoroutine(_waitingCoroutine);
			AlertManager.HideLoading(_payUUID);
		}
	}

	public void OnClickGameNotice()
	{
		NoticeMainSceneCtrl.GetDialog().Init(null);
	}

	public void OnClickSwitch()
	{
		if (LoginBase.loginScript == LoginScript.LoginLocal)
		{
			Debug.LogError("OnClickSwitch");
			Cookie.SetPublic("LOCAL_USER_NAME", string.Empty);
		}
	}

	public void OnClickShowServiceView()
	{
		Debug.LogWarning("暂无客服界面");
	}

	public void OnClickBHMT()
	{
	}

	public void OnClickFacebook()
	{
	}

	private void InitOptions()
	{
		if (!HotApp.inst.IsEditor)
		{
			Debug.unityLogger.filterLogType = UnityEngine.LogType.Error;
		}
		else
		{
			Debug.unityLogger.filterLogType = UnityEngine.LogType.Log;
		}
	}

	public void OnClickRawImage()
	{
		if (!(Startup.buildConfig.productId == "wmsdk_hmt_android") && !(Startup.buildConfig.productId == "wmsdk_hmt_ios"))
		{
			AgeNoticeCtrl.Show();
		}
	}

	private void HideAllBtn()
	{
		Right.gameObject.SetActive(value: false);
		Right.alpha = 0f;
		UP.gameObject.SetActive(value: false);
		UP.alpha = 0f;
		Down.gameObject.SetActive(value: false);
		Down.alpha = 0f;
		StartBtnCanvas.gameObject.SetActive(value: false);
		StartBtnCanvas.alpha = 0f;
	}

	private void ShowAllBtn()
	{
		Right.gameObject.SetActive(value: true);
		Right.DOFade(1f, 0.5f);
		UP.gameObject.SetActive(value: true);
		UP.DOFade(1f, 0.5f);
		Down.gameObject.SetActive(value: true);
		Down.DOFade(1f, 0.5f);
		StartBtnCanvas.gameObject.SetActive(value: true);
		StartBtnCanvas.DOFade(1f, 0.5f);
	}

	public static SceneTimeType SelectBg()
	{
		int hour = DateTime.Now.Hour;
		SceneTimeType result = SceneTimeType.no;
		if (timeArr.Count == 0)
		{
			IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicTimeSlotConfig = LogicCache.DicTimeSlotConfig;
			foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in dicTimeSlotConfig)
			{
				timeArr.Add(int.Parse(dicTimeSlotConfig.get_Item(item.Key).get_Item("time_slot")));
			}
		}
		if (hour < timeArr.get_Item(0) || hour >= timeArr.get_Item(timeArr.Count - 1))
		{
			return SceneTimeType.night;
		}
		for (int i = 0; i < timeArr.Count - 1; i++)
		{
			if (hour >= timeArr.get_Item(i) && hour < timeArr.get_Item(i + 1))
			{
				result = (SceneTimeType)i;
				break;
			}
		}
		return result;
	}

	private IEnumerator Tick()
	{
		while (true)
		{
			SceneTimeType nextTimeType = SelectBg();
			if (nextTimeType != _timeSlotType)
			{
				CanvasGroup nowCanvas = ShowBg(_timeSlotType);
				CanvasGroup canvasGroup = ShowBg(nextTimeType);
				if (nowCanvas != canvasGroup)
				{
					canvasGroup.alpha = 0f;
					canvasGroup.gameObject.SetActive(value: true);
					nowCanvas.DOFade(0f, 0.5f).OnComplete(() =>
					{
						nowCanvas.gameObject.SetActive(value: false);
					});
					canvasGroup.DOFade(1f, 0.5f);
				}
				_timeSlotType = nextTimeType;
			}
			yield return new WaitForSeconds(1f);
		}
	}

	private CanvasGroup ShowBg(SceneTimeType sceneTimeType)
	{
		return sceneTimeType switch
		{
			SceneTimeType.morning => BgArr[0], 
			SceneTimeType.noon => BgArr[1], 
			SceneTimeType.evening => BgArr[2], 
			SceneTimeType.night => BgArr[3], 
			_ => BgArr[0], 
		};
	}

	private void OnApplicationPause(bool pauseStatus)
	{
		if (pauseStatus)
		{
			GameAudioManger.Inst.PauseBGM("story_bgm_005_Stop");
		}
		else
		{
			GameAudioManger.Inst.PlayBGM("story_bgm_005");
		}
	}

	public void DefineChangeLanguage(int index)
	{
		if (_cannotChoooseLanguageList.Contains((Language)index))
		{
			AlertManager.ShowMini("配置完成后通知开放:" + (Language)index);
		}
		else if (index != (int)WMClientLanguage.CurrentLanguage)
		{
			WMClientLanguage.ChangeLanguage((Language)index);
			string languageFlag = WMClientLanguage.CurrentLanguage.ToString();
			WMLanguageJsonManager.Init(languageFlag, StaticJsonManager.GetTableData("t_language_client"));
			LogicCache.Init();
			RefreshLanguageScene();
			AlertManager.ShowMini("当前选择语言为:" + (Language)index);
		}
	}

	public void RefreshLanguageScene()
	{
		WMClientLanguage.SetLanguageTexture(Logo.GetComponent<RawImage>(), "Textures/NewLoading/ui-dl-logo.png");
		if (WMClientLanguage.CurrentLanguage != Language.cn)
		{
			AgeIcon.SetActive(value: false);
		}
		else
		{
			AgeIcon.SetActive(value: true);
		}
		StartText.text = HotBehaviour.LANG("1718");
	}

	public IEnumerator Tick(Text temp, WMCallBackVoid _callBackVoid)
	{
		int countdownTime = 80;
		isTick = true;
		while (countdownTime >= 0)
		{
			temp.text = countdownTime.ToString();
			yield return new WaitForSeconds(1f);
			countdownTime--;
		}
		isTick = false;
		_callBackVoid?.Invoke();
	}

	public void StartTick(Text temp, WMCallBackVoid _callBackVoid)
	{
		StartCoroutine(Tick(temp, _callBackVoid));
	}
}
