using System;
using System.Collections.Generic;
using UnityEngine;

public class LoginMG : LoginBase
{
	public CallBackString _fLoginFailed;

	public CallBackVoid _fCancel;

	public OnLogon3rdSuccess _fSuccess;

	public override void InitSDK(CallBackCommon callback)
	{
		WMSDK.Init("1061", "cn");
		_platForm = "CN_UWP";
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
		else
		{
			if (loginType != LoginType.MG)
			{
				return;
			}
			LoginBase.inst.loginType = loginType;
			if (LoginBase.inst.LoginBaseWaitUUID != null)
			{
				AlertManager.HideLoading(LoginBase.inst.LoginBaseWaitUUID);
			}
			UWPHelper.Instance.LoginUWP((string uid3rd) =>
			{
				if (_fSuccess != null)
				{
					_fSuccess(uid3rd, string.Empty, string.Empty);
				}
			}, (string message) =>
			{
				if (_fLoginFailed != null)
				{
					_fLoginFailed(message);
				}
			});
		}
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
				break;
			case "OnTapTapLoginFailed":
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

	public override void LogOut3rd()
	{
		_ = LoginBase.inst.loginType;
		OnLogoutSuccess();
	}

	public override void OrderGoods(OrderData order)
	{
		string productId = Startup.buildConfig.productId;
		base.OrderGoods(order);
		string customInfo = order.gameOrderId + ";" + order.serverId + ";" + order.userId + ";" + productId + ";" + order.purchaseId + ";" + Startup.buildConfig.version;
		MGPay(order, customInfo);
	}

	private void MGPay(OrderData order, string customInfo)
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
				Debug.LogError("MG请求服务器第一步出错:" + err);
			}
			UWPHelper.Instance.Purchase(order.purchaseId);
		});
	}
}
