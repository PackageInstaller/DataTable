using System;
using System.Collections.Generic;
using UnityEngine;

public class LoginOversea : LoginBase
{
	public CallBackString _fLoginFailed;

	public CallBackVoid _fCancel;

	public OnLogon3rdSuccess _fSuccess;

	public override void InitSDK(CallBackCommon callback)
	{
		WMSDK.Init("10501", "tw");
		WMSDK_Facebook.InitFacebook(null);
		_platForm = "HMT_ANDROID";
		_use3rdUI = true;
		_showUserCenterInMenu = false;
		callback(null, null);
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
			if (loginType != LoginType.Google && loginType != LoginType.Facebook && loginType != LoginType.Email && loginType != LoginType.Guest)
			{
				return;
			}
			LoginBase.inst.loginType = loginType;
			switch (loginType)
			{
			case LoginType.Google:
				LoginGoogle.Inst.OnSignIn(_fSuccess, _fLoginFailed, _fCancel);
				break;
			case LoginType.Facebook:
				DoFacebookLogin(fSuccess, fFailed);
				break;
			case LoginType.Email:
				if (LoginBase.inst.LoginBaseWaitUUID != null)
				{
					AlertManager.HideLoading(LoginBase.inst.LoginBaseWaitUUID);
				}
				if (TraditionalChineseLoginSceneCtrl.isBind)
				{
					TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentCreateId);
				}
				else
				{
					TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLoginAccount);
					ContentLoginAccountCtrl.Init();
				}
				TraditionalChineseLoginSceneCtrl.inst.Login3rdCallBack(fSuccess, fFailed, fCancel);
				break;
			case LoginType.Guest:
				GuestLogin(fSuccess, fFailed);
				break;
			case LoginType.Apple:
				break;
			}
		}
	}

	private void GuestLogin(OnLogon3rdSuccess fSuccess, CallBackString fFailed)
	{
		string text = WMUtilDeviceId.Get();
		fSuccess(text, text, string.Empty);
	}

	private void DoFacebookLogin(OnLogon3rdSuccess fSuccess, CallBackString fFailed)
	{
		try
		{
			WMSDK_Facebook.Login((string uid3rd, string nickName3rd, string ext) =>
			{
				fSuccess(uid3rd, nickName3rd, ext);
			}, (string s) =>
			{
				fFailed(s);
			});
		}
		catch (Exception ex)
		{
			fFailed(ex.Message);
		}
	}

	public override void LogOut3rd()
	{
		if (LoginHelper.IsGoogle())
		{
			LoginGoogle.Inst.OnSignOut();
		}
		OnLogoutSuccess();
	}

	public override void ChangeUser(OnLogon3rdSuccess fSuccess, CallBackString fFailed)
	{
	}

	public override void OrderGoods(OrderData orderData)
	{
		base.OrderGoods(orderData);
		TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentPay);
		ContentPayCtrl.Init(orderData, (int payType) =>
		{
			switch ((PayType)payType)
			{
			case PayType.Google:
				GooglePay(orderData);
				break;
			case PayType.QooApp:
				QooPay(orderData);
				break;
			}
			TraditionalChineseLoginSceneCtrl.inst.CloseNoLoginCancel();
		});
	}

	private void GooglePay(OrderData orderData)
	{
		if (LoginHelper.IsGoogle())
		{
			Order order = new Order();
			order.gameOrderId = orderData.gameOrderId;
			order.serverId = orderData.serverId;
			order.userId = orderData.userId;
			order.purchaseId = orderData.purchaseId;
			order.title = orderData.title;
			order.price = orderData.price;
			string customInfo = order.gameOrderId + ";" + order.serverId + ";" + order.userId + ";" + Startup.buildConfig.productId + ";" + order.purchaseId + ";" + Startup.buildConfig.version;
			IAPHelper.Instance.Purchase(order.purchaseId, order, customInfo);
		}
	}

	private void QooPay(OrderData orderData)
	{
		string purchaseCustomInfoTemp = orderData.gameOrderId + ";" + orderData.serverId + ";" + orderData.userId + ";" + LoginBase.inst.lastLoginRst.product_id_first + ";" + orderData.purchaseId + ";" + Startup.buildConfig.version;
		string userId = Cookie.GetPublic("Username", string.Empty);
		IAPHelper.Instance.QooInit();
		IAPHelper.Instance.QooBindUserID(userId, (string json) =>
		{
			Dictionary<string, object> dictionary = WMJson.Deserialize(json) as Dictionary<string, object>;
			if (!dictionary.ContainsKey("message") || dictionary.get_Item("message").ToString() != "success")
			{
				Debug.LogError("不存在message或者message不为success");
			}
			else
			{
				IAPHelper.Instance.QooPurchase(orderData.purchaseId, orderData.gameOrderId, purchaseCustomInfoTemp, null, null);
			}
		}, QooAppCallBackFailed);
	}

	private void QooAppCallBackFailed(string json)
	{
		Debug.LogError(json);
	}
}
