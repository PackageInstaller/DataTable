using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class LoginBase : HotBehaviour
{
	public delegate void CallbackLoginSuccess(string err, LoginSuccussData data);

	protected string _platForm;

	protected bool _use3rdUI;

	protected bool _showUserCenterInMenu;

	public string UserId = string.Empty;

	public string UserId3rd = string.Empty;

	public string Token = string.Empty;

	public LoginSuccussData lastLoginRst;

	public int age = 100;

	public string birthDay;

	private static bool _loadedLogonComponent;

	private bool _have3rdCallbacked;

	public string LoginBaseWaitUUID;

	private OnLogonRequestSuccess _fSuccess;

	private CallBackString _fFaild;

	private bool _isReEnter;

	public bool isSwitch;

	public string Platform
	{
		[CompilerGenerated]
		get
		{
			return _platForm;
		}
	}

	public bool Use3rdUI
	{
		[CompilerGenerated]
		get
		{
			return _use3rdUI;
		}
	}

	public bool ShowUserCenterInMenu
	{
		[CompilerGenerated]
		get
		{
			return _showUserCenterInMenu;
		}
	}

	public static LoginScript loginScript => (LoginScript)Enum.Parse(typeof(LoginScript), Startup.buildConfig.logonScript);

	public static LoginBase inst
	{
		get
		{
			if (HotApp.inst == null)
			{
				UnityEngine.Debug.LogError("HotApp未初始化");
				return null;
			}
			GameObject go = HotApp.inst.gameObject;
			LoginBase loginBase = go.GetHotComponent<LoginBase>();
			if (loginBase == null)
			{
				if (_loadedLogonComponent)
				{
					UnityEngine.Debug.LogError("err! 第三方登陆组件已加载！");
					return null;
				}
				_loadedLogonComponent = true;
				string logonScript = Startup.buildConfig.logonScript;
				if (WMUtilPlatform.IsEditor)
				{
					UnityEngine.Debug.Log("添加登录脚本：" + logonScript);
				}
				loginBase = (LoginBase)go.AddHotComponent(Type.GetType(logonScript));
				if (loginBase == null)
				{
					WMUtils.Assert(false, "添加登录脚本失败：" + logonScript);
				}
			}
			return loginBase;
		}
	}

	public LoginType loginType { get; set; } = LoginType.None;

	public bool isLogon3rd { get; protected set; }

	public virtual void InitSDK(CallBackCommon callback)
	{
		callback(null, null);
	}

	public virtual void CreateRoleSuccess(string uid)
	{
	}

	public virtual void Login3rd(bool isReEnter, bool isSwitch, OnLogon3rdSuccess fSuccess, CallBackString fFailed, CallBackVoid fCancel, LoginType loginType)
	{
		AlertManager.ShowMini(WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.notInheritThirdInterfaceTip));
	}

	public virtual void LogOut3rd()
	{
		AlertManager.ShowMini(WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.notInheritThirdInterfaceTip));
	}

	public virtual void ChangeUser(OnLogon3rdSuccess fSuccess, CallBackString fFailed)
	{
		AlertManager.ShowMini(WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.notInheritInterfaceTip));
	}

	public virtual void OrderGoods(OrderData order)
	{
		if (inst.loginType != LoginType.Guest)
		{
			return;
		}
		AlertManager.ShowModal(HotBehaviour.LANG("2076"), () =>
		{
			if (LoginHelper.IsQoo())
			{
				inst.loginType = LoginType.Qoo;
				TraditionalChineseLoginSceneCtrl.isBind = true;
				(inst as LoginQooApp).QooLogin();
			}
			else
			{
				TraditionalChineseLoginSceneCtrl.inst.ContentUserCenter.GetHotComponent<ContentUserCenterCtrl>().BindId();
			}
		}, () =>
		{
		}, HotBehaviour.LANG("76"), HotBehaviour.LANG("6"));
	}

	public virtual void OnEnterGame(bool isCreate)
	{
	}

	public virtual void ShowUserCenter3rd()
	{
	}

	public virtual void StopHeartBeats()
	{
	}

	public virtual void Exit(CallBackVoid onProcessFinished)
	{
		if (WMUtilPlatform.OSPlatform == WMOSPlatform.WEB)
		{
			return;
		}
		AlertManager.ShowModal(WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.exitGameTip), () =>
		{
			DoExit();
		}, () =>
		{
			if (onProcessFinished != null)
			{
				onProcessFinished();
			}
		}, string.Empty, string.Empty);
	}

	public virtual void DoExit()
	{
		if (!WMUtilPlatform.IsEditor)
		{
			if ((object)GameAudioManger.Inst != null)
			{
				GameAudioManger.Inst.ClearAll();
			}
			StoryManager.Inst.ForceClose();
			Resources.UnloadUnusedAssets();
			GC.Collect();
			try
			{
				Process.GetCurrentProcess().Kill();
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("LoginBase.DoExit error: " + ex.StackTrace);
				Application.Quit();
			}
		}
	}

	public void Logon(bool isReEnter, bool isSwitch, OnLogonRequestSuccess fSuccess, CallBackString fFaild, CallBackVoid fCancel, LoginType loginType = LoginType.None)
	{
		_fSuccess = fSuccess;
		_fFaild = fFaild;
		_isReEnter = isReEnter;
		this.loginType = loginType;
		isLogon3rd = false;
		try
		{
			Login3rd(isReEnter, isSwitch, Logon3rdCompeleted, fFaild, fCancel, loginType);
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("tryCatch捕获到错误：" + ex.ToString());
			fFaild(ex.ToString());
		}
	}

	public void Logon3rdCompeleted(string uid3rd, string nickName3rd, string ext)
	{
		if ((loginScript == LoginScript.LoginChinese && inst.loginType != LoginType.TapTap) || loginScript == LoginScript.LoginOrigin_CN_IOS)
		{
			if (WMUtilPlatform.OSPlatform == WMOSPlatform.IOS && loginType != LoginType.Email && loginType != LoginType.Phone)
			{
				IosAutoRegisterBy3rd(uid3rd, () =>
				{
					NeedCheckRealname(uid3rd, nickName3rd, ext, () =>
					{
						Logon3rdOK(uid3rd, nickName3rd, ext);
					});
				});
			}
			else
			{
				NeedCheckRealname(uid3rd, nickName3rd, ext, () =>
				{
					Logon3rdOK(uid3rd, nickName3rd, ext);
				});
			}
		}
		else
		{
			Logon3rdOK(uid3rd, nickName3rd, ext);
		}
	}

	private void IosAutoRegisterBy3rd(string uid3rd, WMCallBackVoid wMCallBackVoid)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("appId", (object)WMSDK.appId);
		dictionary.set_Item("username", (object)uid3rd);
		dictionary.set_Item("deviceId", (object)WMUtilDeviceId.Get());
		WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_register.doRegisterByIos", dictionary, (string errmsg, object objRst) =>
		{
			if (string.IsNullOrEmpty(errmsg))
			{
				TraditionalChineseLoginSceneCtrl.inst.lastLoginMail = uid3rd;
				wMCallBackVoid?.Invoke();
			}
		});
	}

	private void Logon3rdOK(string uid3rd, string nickName3rd, string ext)
	{
		UnityEngine.Debug.Log("Logon3rd ok");
		Cookie.SetPublic("Username", uid3rd);
		Cookie.SetPublic("Nickname3rd", nickName3rd);
		Cookie.SetPublic("ext", ext);
		Cookie.SetPublic("LoginType", loginType.ToString());
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.set_Item("Username", uid3rd);
		dictionary.set_Item("Nickname3rd", nickName3rd);
		dictionary.set_Item("ext", ext);
		Cookie.SetPublic(inst.loginType.ToString(), WMJson.Serialize(dictionary));
		isLogon3rd = true;
		if (_isReEnter)
		{
			Logon3rdSuccess(_fSuccess, _fFaild);
		}
		StartCoroutine(DelayedAction(uid3rd, nickName3rd, ext));
		LoginScene.inst?.CheckNoticeChange();
	}

	private IEnumerator DelayedAction(string uid3rd, string nickName3rd, string ext)
	{
		yield return 0;
		if (loginType != LoginType.None)
		{
			ContentLoadSucceedCtrl.Init(loginType, uid3rd, ext);
			TraditionalChineseLoginSceneCtrl.deleteTime = ext;
			if (TraditionalChineseLoginSceneCtrl.isBind)
			{
				BindUser(uid3rd, nickName3rd);
				TraditionalChineseLoginSceneCtrl.isBind = false;
			}
			else
			{
				LoginSucceedCtrl.GetDialog().Show(loginType, uid3rd, ext);
			}
			if (inst.LoginBaseWaitUUID != null)
			{
				AlertManager.HideLoading(inst.LoginBaseWaitUUID);
			}
			TraditionalChineseLoginSceneCtrl.inst.CloseNoLoginCancel();
		}
	}

	private void NeedCheckRealname(string username, string nickName3rd, string ext, WMCallBackVoid wMCallBackVoid)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("appId", (object)WMSDK.appId);
		dictionary.set_Item("username", (object)username);
		WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_realname.checkNeed", dictionary, (string errmsg, object objRst) =>
		{
			if (string.IsNullOrEmpty(errmsg))
			{
				Dictionary<string, object> dictionary2 = objRst as Dictionary<string, object>;
				bool flag = bool.Parse(dictionary2.get_Item("isRealnamePattern").ToString());
				bool flag2 = bool.Parse(dictionary2.get_Item("needRealname").ToString());
				int num = int.Parse(dictionary2.get_Item("realNameAge").ToString());
				string value = dictionary2.get_Item("birthDay").ToString();
				bool flag3 = bool.Parse(dictionary2.get_Item("needBind").ToString());
				flag3 = false;
				string text = dictionary2.get_Item("bindedPhone").ToString();
				string text2 = dictionary2.get_Item("bindedEmail").ToString();
				bool flag4 = bool.Parse(dictionary2.get_Item("isGuest").ToString());
				flag4 = false;
				bool flag5 = bool.Parse(dictionary2.get_Item("isDeleting").ToString());
				UnityEngine.Debug.Log("年龄：" + num);
				DateTime birthDate = Convert.ToDateTime(value);
				inst.birthDay = value;
				inst.age = LogicUtils.CalculateAge(birthDate);
				if (flag2)
				{
					TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentRealname);
					ContentRealname.Init(wMCallBackVoid);
				}
				else
				{
					wMCallBackVoid?.Invoke();
				}
			}
		});
	}

	private void BindUser(string uid3rd, string backNickName3rd)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("uid", (object)int.Parse(LocalPlayer.inst.model.userID));
		dictionary.set_Item("accountId", (object)uid3rd);
		dictionary.set_Item("accountType", (object)loginType.ToString());
		dictionary.set_Item("accountName", (object)backNickName3rd);
		dictionary.set_Item("bindPlat", (object)inst.Platform);
		RpcHttpClient.inst.RpcHttpWait("logon.logic_3rd_account.on_bindUser", dictionary, (object rst) =>
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2021"));
			TraditionalChineseLoginSceneCtrl.isBind = false;
		}, (string errmsg) =>
		{
			loginType = LoginType.Guest;
			AlertManager.ShowMini(errmsg);
		}, () =>
		{
			AlertManager.ShowModalWithOnlyOk(WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.connectFailedTips), () =>
			{
				BindUser(uid3rd, backNickName3rd);
			}, WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.confirm));
		});
	}

	public void Logon3rdSuccess(OnLogonRequestSuccess _fSuccess, CallBackString _fFaild)
	{
		UnityEngine.Debug.Log("Logon3rd ok");
		string uid3rd = Cookie.GetPublic("Username", string.Empty);
		string backNickName3rd = Cookie.GetPublic("Nickname3rd", string.Empty);
		string ext = Cookie.GetPublic("ext", string.Empty);
		GetUserIdBy3rd(uid3rd, backNickName3rd, ext, (string uid, int isHaveAccount) =>
		{
			LocalPlayer.inst.model.SetUserId(uid);
			bool flag = false;
			string text = PlayerPrefs.GetString("whiteList", null);
			if (text != null && text.Contains(uid3rd))
			{
				flag = true;
				NeteaseValideInfo.inst.isWhiteAccount = true;
				NeteaseValideInfo.inst.username = uid3rd;
			}
			if (isHaveAccount == 0 && flag)
			{
				getPrepareAreaInfo((string beforeErr, LoginSuccussData prepareArea) =>
				{
					if (beforeErr != null)
					{
						_fFaild?.Invoke(beforeErr);
					}
				}, (Dictionary<string, object> tempDic) =>
				{
					SelectScene dialog = SelectScene.GetDialog(AlertManager.DefaultCanvas.transform);
					dialog.Show(tempDic, (string _selectAreaId) =>
					{
						UnityEngine.Debug.LogError("uid:" + uid + ",uid3rd:" + uid3rd + ",backNickName3rd:" + backNickName3rd);
						ProcessOurLogon(uid, uid3rd, backNickName3rd, ext, _selectAreaId, (string err, LoginSuccussData loginSuccessData) =>
						{
							if (err != null)
							{
								_fFaild?.Invoke(err);
							}
							else
							{
								RefreshLoginData(loginSuccessData);
								NeteaseLog.SendIdentificationMessage();
								_fSuccess?.Invoke(loginSuccessData);
							}
						});
					});
				});
			}
			else
			{
				ProcessOurLogon(uid, uid3rd, backNickName3rd, ext, null, (string err, LoginSuccussData loginSuccessData) =>
				{
					if (err != null)
					{
						_fFaild?.Invoke(err);
					}
					else
					{
						RefreshLoginData(loginSuccessData);
						NeteaseLog.SendIdentificationMessage();
						_fSuccess?.Invoke(loginSuccessData);
					}
				});
			}
		}, (string err) =>
		{
			_fFaild?.Invoke(err);
		});
	}

	public void getPrepareAreaInfo(CallbackLoginSuccess callback, CallBackDic callbackDic)
	{
		RpcHttpClient.inst.RpcHttpWait("logon.logic_3rd_account.on_get_prepareArea", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			List<object> list = dictionary.get_Item("areaInfo") as List<object>;
			List<Dictionary<string, string>> list2 = new List<Dictionary<string, string>>();
			for (int i = 0; i < list.Count; i++)
			{
				Dictionary<string, object> dictionary2 = list.get_Item(i) as Dictionary<string, object>;
				Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
				foreach (KeyValuePair<string, object> item in dictionary2)
				{
					dictionary3.Add(item.Key, item.Value.ToString());
				}
				list2.Add(dictionary3);
			}
			int num = 0;
			Dictionary<string, object> dictionary4 = new Dictionary<string, object>();
			for (int j = 0; j < list2.Count; j++)
			{
				dictionary4.set_Item(list2.get_Item(j).get_Item("MainServer"), (object)list2.get_Item(j).get_Item("AreaId"));
			}
			callbackDic(dictionary4);
		}, (string errmsg) =>
		{
			callback(errmsg, null);
		}, () =>
		{
			AlertManager.ShowModalWithOnlyOk(WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.connectFailedTips), () =>
			{
				getPrepareAreaInfo(callback, callbackDic);
			}, WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.confirm));
		});
	}

	public void ProcessOurLogon(string uid, string uid3rd, string nickName3rd, string logon3rdExt, string selectAreaId, CallbackLoginSuccess callback)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("uid", (object)uid);
		dictionary.set_Item("platform", (object)inst.Platform);
		dictionary.set_Item("logon3rdExt", (object)logon3rdExt);
		dictionary.set_Item("product_id", (object)Startup.buildConfig.productId);
		dictionary.set_Item("product_version", (object)Startup.buildConfig.version);
		dictionary.set_Item("product_osplatform", (object)WMUtilPlatform.OSPlatform.ToString());
		dictionary.set_Item("product_isIL2CPP", (object)(WMUtilPlatform.IsIL2CPP ? 1 : 0));
		dictionary.set_Item("product_isEditor", (object)(WMUtilPlatform.IsEditor ? 1 : 0));
		DeviceInfo deviceInfo = WMUtils.DeviceInfo;
		dictionary.set_Item("device_unique_id", (object)deviceInfo.deviceId);
		dictionary.set_Item("device_os", (object)deviceInfo.deviceSystem);
		dictionary.set_Item("device_model", (object)deviceInfo.deviceModel);
		dictionary.set_Item("dllVersion", (object)Startup.versionConfig.dllVersion);
		dictionary.set_Item("bundleVer", (object)Startup.versionConfig.bundleVer);
		dictionary.set_Item("selectAreaId", (object)selectAreaId);
		dictionary.set_Item("accountName", (object)uid3rd);
		dictionary.set_Item("loginType", (object)inst.loginType.ToString());
		dictionary.set_Item("age", (object)inst.age);
		RpcHttpClient.inst.RpcHttpWait("logon.logic_logon.on_logon", dictionary, (object rst) =>
		{
			object obj;
			try
			{
				string input = rst.ToString();
				string json = WMUtilEncrypt.Base64Decrypt(input);
				obj = WMJson.Deserialize(json);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("解析后台返回出现错误：" + ex);
				return;
			}
			Dictionary<string, object> dictionary2 = obj as Dictionary<string, object>;
			uid = dictionary2.get_Item("uid").ToString();
			string token = dictionary2.get_Item("token").ToString();
			string maintainTips = dictionary2.get_Item("maintainTips").ToString();
			int areaId = int.Parse(dictionary2.get_Item("areaId").ToString());
			string ip = dictionary2.get_Item("ip").ToString();
			int port = int.Parse(dictionary2.get_Item("tcpPort").ToString());
			int checkInterval = int.Parse(dictionary2.get_Item("checkInterval").ToString());
			int checkTimeout = int.Parse(dictionary2.get_Item("checkTimeout").ToString());
			int timeZoneOffset = int.Parse(dictionary2.get_Item("timeZoneOffset").ToString());
			string product_id_first = dictionary2.get_Item("product_id_first").ToString();
			string groupId = dictionary2.get_Item("host_num").ToString();
			int loginDayth = int.Parse(dictionary2.get_Item("loginDayth").ToString());
			RpcHttpClient.inst.SetupUid(uid, token, WMClientLanguage.CurrentLanguage.ToString());
			LoginSuccussData data = new LoginSuccussData(uid, uid3rd, areaId, token, maintainTips, ip, port, checkInterval, checkTimeout, timeZoneOffset, product_id_first, groupId, loginDayth);
			callback(null, data);
		}, (string errmsg) =>
		{
			if (errmsg.StartsWith("ERROR_VERSION"))
			{
				string[] array = errmsg.Split('#');
				string downloadUrl = array[1];
				string versionTip = array[2];
				Startup.ShowVersionNotMatch(downloadUrl, versionTip);
				callback(errmsg, null);
			}
			else if (errmsg.StartsWith("BLACK_LIST"))
			{
				string[] array2 = errmsg.Split('#');
				string errTip = array2[1];
				InterdictionDialogCtrl.Show().Init(errTip);
				callback(errmsg, null);
			}
			else if (errmsg.StartsWith("MAINTANCE"))
			{
				string[] array3 = errmsg.Split('#');
				string content = array3[1];
				NoticeTipSceneCtrl.GetDialog(content);
				callback(errmsg, null);
			}
			else
			{
				callback(errmsg, null);
			}
		}, () =>
		{
			AlertManager.ShowModalWithOnlyOk(WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.connectFailedTips), () =>
			{
				ProcessOurLogon(uid, uid3rd, nickName3rd, logon3rdExt, selectAreaId, callback);
			}, WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.confirm));
		});
	}

	public void GetUserIdBy3rd(string accountId, string accountName, string ext, CallBackStringInt fSuccess, CallBackString fFailed)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("accountId", (object)accountId);
		dictionary.set_Item("accountType", (object)inst.loginType.ToString());
		dictionary.set_Item("platform", (object)inst.Platform);
		dictionary.set_Item("accountName", (object)accountName);
		dictionary.set_Item("aid", (object)ext);
		dictionary.set_Item("age", (object)inst.age);
		RpcHttpClient.inst.RpcHttpWait("logon.logic_3rd_account.on_logon", dictionary, (object rst) =>
		{
			object obj;
			try
			{
				string input = rst.ToString();
				string json = WMUtilEncrypt.Base64Decrypt(input);
				obj = WMJson.Deserialize(json);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("解析后台返回出现错误：" + ex);
				return;
			}
			Dictionary<string, object> dictionary2 = obj as Dictionary<string, object>;
			string value = dictionary2.get_Item("uid").ToString();
			int value2 = int.Parse(dictionary2.get_Item("isHaveAccount").ToString());
			if (loginType != LoginType.Email && loginType != LoginType.Phone && dictionary2.ContainsKey("deleteTime"))
			{
				TraditionalChineseLoginSceneCtrl.deleteTime = dictionary2.get_Item("deleteTime").ToString();
			}
			if (fSuccess != null)
			{
				fSuccess(value, value2);
			}
		}, (string errmsg) =>
		{
			if (fFailed != null)
			{
				fFailed(errmsg);
			}
		}, () =>
		{
			AlertManager.ShowModalWithOnlyOk(WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.connectFailedTips), () =>
			{
				GetUserIdBy3rd(accountId, accountName, ext, fSuccess, fFailed);
			}, WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.confirm));
		});
	}

	private void ShowVersionNotMatch(string downloadUrl, string versionTip)
	{
		AlertManager.ShowModalWithOnlyOk(versionTip, () =>
		{
			Application.OpenURL(downloadUrl);
			ShowVersionNotMatch(downloadUrl, versionTip);
		}, string.Empty);
	}

	public void OnLogoutSuccess()
	{
		isSwitch = true;
		loginType = LoginType.None;
		Cookie.SetPublic("Username", string.Empty);
		Cookie.SetPublic("Nickname3rd", string.Empty);
		Cookie.SetPublic("Password", string.Empty);
		Cookie.SetPublic("LoginType", string.Empty);
		Cookie.SetPublic("isReadPrivacyPolicy", "false");
		inst.isLogon3rd = false;
		inst.lastLoginRst = null;
		inst.UserId = string.Empty;
		inst.UserId3rd = string.Empty;
		inst.Token = string.Empty;
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.LoginScene))
		{
			TraditionalChineseLoginSceneCtrl.inst.CloseNoLoginCancel();
			HotApp.inst.GotoLoginView();
		}
	}

	public void RefreshLoginData(LoginSuccussData data)
	{
		lastLoginRst = data;
		UserId = data.uid;
		UserId3rd = data.uid3rd;
		Token = data.token;
	}
}
