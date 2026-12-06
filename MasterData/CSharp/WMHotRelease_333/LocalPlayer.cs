using System;
using System.Collections.Generic;
using UnityEngine;

public class LocalPlayer
{
	private static LocalPlayer _inst;

	private LoginSuccussData _loginSuccussData;

	private LoadingCircle _loading;

	private string _login_time;

	private bool isEntering;

	public MailInfoCtrl mailInfo;

	public static LocalPlayer inst
	{
		get
		{
			if (_inst == null)
			{
				_inst = new LocalPlayer();
			}
			return _inst;
		}
	}

	public PlayerModel model { get; private set; } = new PlayerModel();

	public void ReEnterGame()
	{
		string waitUUID = null;
		try
		{
			if (isEntering)
			{
				Debug.LogWarning("正在进入游戏，忽略 ReEnterGame！");
				return;
			}
			isEntering = true;
			waitUUID = AlertManager.ShowLoading();
			LoginBase.inst.Logon(isReEnter: true, isSwitch: false, (LoginSuccussData data) =>
			{
				if (!string.IsNullOrEmpty(data.maintainTips))
				{
					isEntering = false;
					AlertManager.HideLoading(waitUUID);
					AlertManager.Show(data.maintainTips);
				}
				else if (RpcClient.inst.isConnected)
				{
					isEntering = false;
					AlertManager.HideLoading(waitUUID);
					RpcClient.inst.SetupUid(data.uid, data.token, data.checkInterval, data.checkTimeout, data.timeZoneOffset);
					CheckHotFixAndServerStatus(() =>
					{
						EnterGame(data, null, enterGame: false);
					});
				}
				else
				{
					RpcClient.inst.CreateTcpClient(data.ip, data.port, WMClientLanguage.CurrentLanguage.ToString(), (string ip, object portObj) =>
					{
						Debug.Log("TcpClient CreateTcpClient OK");
						isEntering = false;
						AlertManager.HideLoading(waitUUID);
						RpcClient.inst.SetupUid(data.uid, data.token, data.checkInterval, data.checkTimeout, data.timeZoneOffset);
						CheckHotFixAndServerStatus(() =>
						{
							EnterGame(data, null, enterGame: false);
						});
					}, (string err) =>
					{
					}, string.Empty);
				}
			}, (string err) =>
			{
				Debug.LogError(err);
				isEntering = false;
				AlertManager.HideLoading(waitUUID);
				AlertManager.ShowModalWithOnlyOk(err, () =>
				{
					ReEnterGame();
				}, string.Empty);
			}, () =>
			{
				isEntering = false;
				AlertManager.HideLoading(waitUUID);
				LoginBase.inst.LogOut3rd();
			}, LoginBase.inst.loginType);
		}
		catch (Exception ex)
		{
			if (waitUUID != null)
			{
				AlertManager.HideLoading(waitUUID);
			}
			Debug.LogError(ex.ToString());
			AlertManager.Show(ex.Message);
		}
	}

	private void CheckHotFixAndServerStatus(WMCallBackVoid callBackVoid)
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
								callBackVoid?.Invoke();
							}
						}
					}
				}
			}, (string errmsg) =>
			{
				string msg = WMClientLanguage.GetString("Key629");
				AlertManager.ShowMini(msg);
				Debug.LogError("进入游戏时请求版本信息失败，错误信息：" + errmsg);
			});
		}
		else
		{
			callBackVoid?.Invoke();
		}
	}

	public void EnterGame(LoginSuccussData loginRst, LoadingCircle loading = null, bool enterGame = true, bool isCreate = false)
	{
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("uid", (object)loginRst.uid);
			dictionary.set_Item("areaId", (object)loginRst.areaId);
			_loginSuccussData = loginRst;
			_loading = loading;
			dictionary.set_Item("platform", (object)LoginBase.inst.Platform);
			dictionary.set_Item("product_id", (object)Startup.buildConfig.productId);
			dictionary.set_Item("product_version", (object)Startup.buildConfig.version);
			dictionary.set_Item("token", (object)LoginBase.inst.Token);
			dictionary.set_Item("loginType", (object)LoginBase.inst.loginType.ToString());
			DeviceInfo deviceInfo = WMUtils.DeviceInfo;
			dictionary.set_Item("device_unique_id", (object)deviceInfo.deviceId);
			dictionary.set_Item("device_os", (object)deviceInfo.deviceSystem);
			dictionary.set_Item("device_model", (object)LoginNeteaseNoHot.GetDeviceInfo());
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			dictionary2 = LoginSendMessageNoHot.initSendDeviceInfo();
			dictionary.set_Item("pushToken", (object)LoginNeteaseNoHot.PushToken);
			dictionary.set_Item("device_info", (object)dictionary2);
			dictionary.set_Item("birthDay", (object)LoginBase.inst.birthDay);
			RpcClient.inst.RpcWait("main.logic_player.on_enter", dictionary, (object rst1) =>
			{
				if (loading != null)
				{
					loading.SetProgress(0.8f);
				}
				Dictionary<string, object> dictionary3 = rst1 as Dictionary<string, object>;
				if (dictionary3.ContainsKey("state") && dictionary3.get_Item("state").ToString() == "ERROR_NOT_EXISTED")
				{
					if (isCreate)
					{
						AlertManager.Show("ERROR_CREATE_ROLE");
					}
					else
					{
						loading.SetProgress(1f, () =>
						{
							WMSceneManager.inst.Forward(Scenes.BeginnerGuideStandAloneScene);
						});
					}
				}
				else
				{
					object objPlayerInfo = dictionary3.get_Item("playerInfo");
					InitRoleInfo(objPlayerInfo);
					if (enterGame)
					{
						if (loading != null)
						{
							loading.SetProgress(1f, () =>
							{
								DoForwardMain(isCreate);
							});
						}
						else
						{
							DoForwardMain(isCreate);
						}
					}
				}
			}, (string errmsg) =>
			{
				Debug.LogError(errmsg);
			});
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
			AlertManager.Show(ex.Message);
		}
	}

	private void DoForwardMain(bool isCreate)
	{
		HotApp.inst.isEnterGame = true;
		LoginBase.inst.OnEnterGame(isCreate);
		if (!WMUtilPlatform.IsEditor)
		{
			LoginNeteaseNoHot.RegistNHPHeartBeat();
		}
		HotApp.inst.StartHeartBeats();
		HotApp.inst.StartAsynStrengthAddTick();
		CheckForward();
	}

	private void CheckForward()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("event_type", (object)"LoginRole");
		RpcClient.inst.RpcWithoutBack("logic_logout.on_netease_log_event", dictionary);
		if (!PlayerGuideCtrl.HasFinished(model.guide_stage))
		{
			WMSceneManager.inst.Forward(Scenes.BeginnerGuideScene);
		}
		else
		{
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	private void InitRoleInfo(object objPlayerInfo)
	{
		PlayerModel playerModel = new PlayerModel();
		playerModel.RefreshSelfPlayerModel(objPlayerInfo);
		model = playerModel;
		Cookie.InitCookiesPrivate(playerModel.playerID);
		Cookie.SetPrivate("Layer", "1");
		Cookie.SetPrivate("NeedShowMainAds", "true");
		Dictionary<string, object> dictionary = objPlayerInfo as Dictionary<string, object>;
		CardManager.Inst.Startup(dictionary.get_Item("card_info") as List<object>);
		CardGroupManager.Inst.Startup(dictionary.get_Item("card_group_normal") as Dictionary<string, object>, dictionary.get_Item("card_group_support") as Dictionary<string, object>);
		AdvMonthCardSceneCtrl.OperateRPCookieOnRoleEnter(dictionary);
	}

	public void CrateNewRole()
	{
		RoleCreateSceneData objParam = new RoleCreateSceneData(_loginSuccussData, _loading);
		WMSceneManager.inst.Forward(Scenes.RoleCreateScene, objParam);
	}

	public void Clear()
	{
		model?.Clear();
	}
}
