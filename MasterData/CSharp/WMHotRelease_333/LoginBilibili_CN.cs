using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class LoginBilibili_CN : LoginBase
{
	private OnLogon3rdSuccess _fLoginSuccess;

	private CallBackString _fLoginFailed;

	private const string _bilibiliServerId = "10657";

	private const string _bilibiliServerName = "bilibili区";

	public override void InitSDK(CallBackCommon callback)
	{
		_platForm = "BILIBILI_CN_ANDROID";
		_use3rdUI = true;
		_showUserCenterInMenu = false;
		CommonSDKInterface.inst.Listen("bilibili_cn", OnReceiveMessage);
		callback?.Invoke(null, null);
	}

	public override void Login3rd(bool isReEnter, bool isSwitch, OnLogon3rdSuccess fSuccess, CallBackString fFailed, CallBackVoid fCancel, LoginType loginType)
	{
		TryStopLoginLoading();
		_fLoginSuccess = fSuccess;
		_fLoginFailed = fFailed;
		WMUtils.AndroidCall("login");
	}

	private void OnLoginSucceed(string paramArrStr)
	{
		string[] array = paramArrStr.Split(';');
		string uid = array[0];
		string userName = array[1];
		string value = array[2];
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("uid", (object)uid);
		dictionary.set_Item("access_key", (object)value);
		RpcHttpClient.inst.RpcHttpWait("logon.logic_bilibili_auth.sessionVerify", dictionary, (object rst) =>
		{
			LoginBase.inst.age = 19;
			LoginBase.inst.birthDay = LogicUtils.CalculateBirthdayFromAge(LoginBase.inst.age).ToString("yyyy-MM-dd");
			_fLoginSuccess(uid, userName, string.Empty);
		}, (string err) =>
		{
			UnityEngine.Debug.LogError("LoginBilibili_CN.OnLoginSucceed error: " + err.ToString());
			_fLoginFailed(err.ToString());
		}, () =>
		{
			OnLoginSucceed(paramArrStr);
		});
	}

	private void TryStopLoginLoading()
	{
		if (LoginBase.inst.LoginBaseWaitUUID != null)
		{
			AlertManager.HideLoading(LoginBase.inst.LoginBaseWaitUUID);
		}
	}

	public override void OnEnterGame(bool isCreate)
	{
		PlayerModel model = LocalPlayer.inst.model;
		string text = "10657";
		string text2 = "bilibili区";
		string userID = model.userID;
		string nickname = model.nickname;
		if (isCreate)
		{
			WMUtils.AndroidCall("onCreateRole", nickname, userID);
		}
		WMUtils.AndroidCall("onEnterGame", text, text2, userID, nickname);
	}

	private void OnLoginFailed(string msg)
	{
		_fLoginFailed(msg);
	}

	public override void LogOut3rd()
	{
		WMUtils.AndroidCall("logout");
	}

	public override void StopHeartBeats()
	{
		WMUtils.AndroidCall("stopHeartBeats");
	}

	public override void DoExit()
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
			UnityEngine.Debug.LogWarning(ex.StackTrace);
			Application.Quit();
		}
	}

	public override void OrderGoods(OrderData order)
	{
		PlayerModel model = LocalPlayer.inst.model;
		string uid = Cookie.GetPublic("Username", string.Empty);
		string userName = Cookie.GetPublic("Nickname3rd", string.Empty);
		string roleName = model.nickname;
		string serverId = "10657";
		string priceCent = (float.Parse(order.price) * 100f).ToString();
		string fwzCount = "0";
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicGoodsConfig.get_Item(order.purchaseId);
		if (readOnlyDictionary.get_Item("goods_type") == 0.ToString())
		{
			string[] array = readOnlyDictionary.get_Item("resInfo").Split('-');
			fwzCount = array[2];
		}
		string gameOrderId = order.gameOrderId;
		string title = order.title;
		string desc = readOnlyDictionary.get_Item("desc");
		string customInfo = order.gameOrderId + ";" + order.serverId + ";" + order.userId + ";" + LoginBase.inst.lastLoginRst.product_id_first + ";" + order.purchaseId + ";" + Startup.buildConfig.version;
		string deliverUrl = string.Empty;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("total_fee", (object)priceCent);
		dictionary.set_Item("game_money", (object)fwzCount);
		dictionary.set_Item("out_trade_no", (object)gameOrderId);
		dictionary.set_Item("notify_url", (object)deliverUrl);
		RpcHttpClient.inst.RpcHttpWait("logon.pay_Bilibili.get_order_sign", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			string text = dictionary2.get_Item("order_sign").ToString();
			WMUtils.AndroidCall("pay", uid, userName, roleName, serverId, priceCent, fwzCount, gameOrderId, title, desc, customInfo, deliverUrl, text);
		}, (string err) =>
		{
			UnityEngine.Debug.LogError("LoginBilibili_CN.OrderGoods error: " + err.ToString());
			AlertManager.ShowMini(err.ToString());
		}, () =>
		{
			OrderGoods(order);
		});
	}

	private void OnPaySucceed()
	{
		AlertManager.ShowMini(HotBehaviour.LANG("2163"));
	}

	private void OnPayFailed(string msg)
	{
		AlertManager.ShowMini(msg);
	}

	private void OnAccountInvalid()
	{
		AlertManager.ShowModalWithOnlyOk("529", null, string.Empty);
		HotApp.inst.GotoLoginView();
	}

	private void OnLogoutFailed(string msg)
	{
		AlertManager.ShowMini(msg);
	}

	public void OnReceiveMessage(string jsonStr)
	{
		try
		{
			Dictionary<string, object> dictionary = WMJson.Deserialize(jsonStr) as Dictionary<string, object>;
			switch (dictionary.get_Item("method").ToString())
			{
			case "DoExit":
				DoExit();
				break;
			case "OnLoginSucceed":
				OnLoginSucceed(dictionary.get_Item("param").ToString());
				break;
			case "OnLoginFailed":
				OnLoginFailed(dictionary.get_Item("param").ToString());
				break;
			case "OnPaySucceed":
				OnPaySucceed();
				break;
			case "OnPayFailed":
				OnPayFailed(dictionary.get_Item("param").ToString());
				break;
			case "OnAccountInvalid":
				OnAccountInvalid();
				break;
			case "OnLogoutSucceed":
				OnLogoutSuccess();
				if (WMSceneManager.inst.CurSceneData.cmd == Scenes.LoginScene)
				{
					LoginScene.inst.DoLogin(isSwitch: false, LoginType.Bilibili);
				}
				break;
			case "OnLogoutFailed":
				OnLogoutFailed(dictionary.get_Item("param").ToString());
				break;
			case "OnUnregisterSucceed":
				OnUnregisterSucceed();
				break;
			case "OnUnregisterFailed":
				OnUnregisterFailed(dictionary.get_Item("param").ToString());
				break;
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("LoginBilibili_CN.OnReceiveMessage报错,换为WMJson解析,错误信息:" + ex.ToString());
		}
	}

	public static void UnregisterAccount()
	{
		PlayerModel model = LocalPlayer.inst.model;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("role_name", (object)model.nickname);
		dictionary.set_Item("server_name", (object)"bilibili区");
		dictionary.set_Item("level", (object)model.level.ToString());
		dictionary.set_Item("time", (object)HotHelper.TimeMan(WMUtilTime.GetTimeZone(), model.create_time, "yyyy.MM.dd"));
		List<object> list = new List<object>();
		list.Add(dictionary);
		WMUtils.AndroidCall("accountUnregister", WMJson.Serialize(list));
	}

	private void OnUnregisterSucceed()
	{
		ContentDelectIdCtrl.Delete3rdUser((object rst) =>
		{
			LoginBase.inst.LogOut3rd();
		});
	}

	private void OnUnregisterFailed(string msg)
	{
		if (string.IsNullOrEmpty(msg))
		{
			msg = HotBehaviour.LANG("2169");
		}
		AlertManager.ShowMini(msg);
	}
}
