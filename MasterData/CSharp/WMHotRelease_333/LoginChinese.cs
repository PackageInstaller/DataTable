using System;
using System.Collections.Generic;
using UnityEngine;

public class LoginChinese : LoginBase
{
	public CallBackString _fLoginFailed;

	public CallBackVoid _fCancel;

	public OnLogon3rdSuccess _fSuccess;

	public override void InitSDK(CallBackCommon callback)
	{
		WMSDK.Init("1061", "cn");
		_platForm = "CN_ANDROID";
		_use3rdUI = true;
		_showUserCenterInMenu = false;
		callback(null, null);
		CommonSDKInterface.inst.Listen("cn", OnReceiveMessage);
	}

	public override void Login3rd(bool isReEnter, bool isSwitch, OnLogon3rdSuccess fSuccess, CallBackString fFailed, CallBackVoid fCancel, LoginType loginType)
	{
		_fLoginFailed = fFailed;
		_fCancel = fCancel;
		_fSuccess = fSuccess;
		if (isSwitch)
		{
			LogOut3rd();
		}
		if (isReEnter && !string.IsNullOrEmpty(UserId3rd))
		{
			fSuccess(UserId3rd, Cookie.GetPublic("Nickname3rd", string.Empty), string.Empty);
		}
		else if (loginType == LoginType.Email || loginType == LoginType.Phone || loginType == LoginType.TapTap)
		{
			LoginBase.inst.loginType = loginType;
			if (LoginBase.inst.LoginBaseWaitUUID != null)
			{
				AlertManager.HideLoading(LoginBase.inst.LoginBaseWaitUUID);
			}
			switch (loginType)
			{
			case LoginType.Email:
				TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLoginAccount);
				ContentLoginAccountCtrl.Init();
				TraditionalChineseLoginSceneCtrl.inst.Login3rdCallBack(fSuccess, fFailed, fCancel);
				break;
			case LoginType.Phone:
				TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLoginPhone);
				ContentLoginPhone.Init();
				TraditionalChineseLoginSceneCtrl.inst.Login3rdCallBack(fSuccess, fFailed, fCancel);
				break;
			case LoginType.TapTap:
				LoginTapTap();
				break;
			}
		}
	}

	private void LoginTapTap()
	{
		WMUtils.AndroidCall("LoginTapTap");
	}

	public override void CreateRoleSuccess(string uid)
	{
		if (Startup.buildConfig.productId == "wmsdk_cn_juliang")
		{
			WMUtils.AndroidCall("OnJuliangRegister", loginType.ToString());
		}
	}

	public void OnReceiveMessage(string jsonStr)
	{
		try
		{
			Dictionary<string, object> dictionary = WMJson.Deserialize(jsonStr) as Dictionary<string, object>;
			switch (dictionary.get_Item("method").ToString())
			{
			case "OnTapTapLoginSucceed":
				OnTapTapLoginSucceed(dictionary.get_Item("param").ToString());
				break;
			case "OnTapTapLoginFailed":
				OnTapTapLoginFailed(dictionary.get_Item("param").ToString());
				break;
			case "OnTapTapLogoutSucceed":
				OnLogoutSuccess();
				break;
			case "OnTapTapForceGotoLogin":
				HotApp.inst.GotoLoginView();
				break;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("LoginLocal.OnReceiveMessage报错,换为WMJson解析,错误信息:" + ex.ToString());
		}
	}

	private void OnTapTapLoginSucceed(string paramArrStr)
	{
		string[] paramArr = paramArrStr.Split(';');
		string value = paramArr[0];
		string value2 = paramArr[1];
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("keyId", (object)value);
		dictionary.set_Item("macKey", (object)value2);
		RpcHttpClient.inst.RpcHttpWait("logon.logic_taptap_oauth.tapTapOauthLogin", dictionary, (object rst) =>
		{
			LoginBase.inst.age = 18;
			LoginBase.inst.birthDay = LogicUtils.CalculateBirthdayFromAge(LoginBase.inst.age).ToString("yyyy-MM-dd");
			string text = paramArr[2];
			_fSuccess(text, text, string.Empty);
		}, (string err) =>
		{
			Debug.LogError("LoginLocal.OnTapTapLoginSucceed error: " + err.ToString());
			_fLoginFailed(err.ToString());
		}, () =>
		{
			OnTapTapLoginSucceed(paramArrStr);
		});
	}

	private void OnTapTapLoginFailed(string msg)
	{
		_fLoginFailed(msg);
	}

	public override void LogOut3rd()
	{
		LoginType loginType = LoginBase.inst.loginType;
		if (loginType == LoginType.TapTap)
		{
			WMUtils.AndroidCall("LogoutTapTap");
		}
		else
		{
			OnLogoutSuccess();
		}
	}

	public override void OrderGoods(OrderData order)
	{
		string productId = Startup.buildConfig.productId;
		base.OrderGoods(order);
		string customInfo = order.gameOrderId + ";" + order.serverId + ";" + order.userId + ";" + productId + ";" + order.purchaseId + ";" + Startup.buildConfig.version;
		TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentPay);
		ContentPayCtrl.Init(order, (int payType) =>
		{
			switch ((PayType)payType)
			{
			case PayType.WXPay:
				CheckAndOpenWXPay(order, customInfo);
				break;
			case PayType.AliPay:
				AliPay(order, customInfo);
				break;
			}
			TraditionalChineseLoginSceneCtrl.inst.CloseNoLoginCancel();
		});
	}

	private void AliPay(OrderData order, string customInfo)
	{
		string value = "https://yanmie.trinitygears-perimeter.com:5660/rpc/pay_wmsdk.callback";
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("appId", (object)WMSDK.appId);
		dictionary.set_Item("customInfo", (object)customInfo);
		dictionary.set_Item("title", (object)order.title);
		dictionary.set_Item("purchaseId", (object)order.purchaseId);
		dictionary.set_Item("price", (object)order.price);
		dictionary.set_Item("deliverUrl", (object)value);
		WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_pay_alipay_app.request_pay", dictionary, (string err, object payResult) =>
		{
			if (!string.IsNullOrEmpty(err))
			{
				Debug.LogError("支付宝请求服务器第一步出错:" + err);
			}
			HotApp.jo.Call("aliPay", payResult);
		});
	}

	private void CheckAndOpenWXPay(OrderData order, string customInfo)
	{
		if (HotApp.jo.Call<bool>("CheckWXAppInstalled", Array.Empty<object>()))
		{
			WXPay(order, customInfo);
		}
		else
		{
			WMSDK.PayWithCmd("wmsdk.logic_pay_wechat_qrcode.do", order.serverId, order.userId, order.purchaseId, float.Parse(order.price), order.title, customInfo, string.Empty);
		}
	}

	private void WXPay(OrderData order, string customInfo)
	{
		string empty = string.Empty;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("appId", (object)WMSDK.appId);
		dictionary.set_Item("customInfo", (object)customInfo);
		dictionary.set_Item("title", (object)order.title);
		dictionary.set_Item("purchaseId", (object)order.purchaseId);
		dictionary.set_Item("price", (object)order.price);
		dictionary.set_Item("deliverUrl", (object)empty);
		WMSDKHelper.Request(WMSDK.wmsdkUrl, "wmsdk.logic_pay_wechat_app.request_pay", dictionary, (string err, object payResult) =>
		{
			if (!string.IsNullOrEmpty(err))
			{
				Debug.LogError("微信请求服务器第一步出错:" + err);
				AlertManager.ShowMini(err);
			}
			else
			{
				Dictionary<string, object> dictionary2 = payResult as Dictionary<string, object>;
				WMUtils.AndroidCall("WXPay", WMJson.Serialize(dictionary2.get_Item("data")));
			}
		});
	}

	public static void OpenTapTapReview()
	{
		if (!WMUtilPlatform.IsEditor && LoginHelper.IsTapTapPackage)
		{
			WMUtils.AndroidCall("tapTapReview");
		}
	}
}
