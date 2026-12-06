using System;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

public class LoginOrigin_CN_IOS : LoginBase
{
	public override void InitSDK(CallBackCommon callback)
	{
		_platForm = "CN_IOS";
		_use3rdUI = true;
		_showUserCenterInMenu = false;
		WMSDK.Init("1060", "cn");
		WMSDK_Apple.Init();
		callback(null, null);
	}

	public override void Login3rd(bool isReEnter, bool isSwitch, OnLogon3rdSuccess fSuccess, CallBackString fFailed, CallBackVoid fCancel, LoginType loginType)
	{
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
			if (loginType != LoginType.Email && loginType != LoginType.Apple && loginType != LoginType.GameCenter && loginType != LoginType.Phone)
			{
				return;
			}
			LoginBase.inst.loginType = loginType;
			if (LoginBase.inst.LoginBaseWaitUUID != null)
			{
				AlertManager.HideLoading(LoginBase.inst.LoginBaseWaitUUID);
			}
			switch (loginType)
			{
			case LoginType.Apple:
				DoAppleLogin(fSuccess, fFailed);
				break;
			case LoginType.Email:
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
			case LoginType.GameCenter:
				DoGameCenterLogin(fSuccess, fFailed);
				break;
			case LoginType.Phone:
				TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLoginPhone);
				ContentLoginPhone.Init();
				TraditionalChineseLoginSceneCtrl.inst.Login3rdCallBack(fSuccess, fFailed, fCancel);
				break;
			}
		}
	}

	private void GuestLogin(OnLogon3rdSuccess fSuccess, CallBackString fFailed)
	{
		string text = WMUtilDeviceId.Get();
		fSuccess(text, text, string.Empty);
	}

	public override void LogOut3rd()
	{
		LoginType loginType = LoginBase.inst.loginType;
		if (loginType == LoginType.Facebook)
		{
			WMSDK_Facebook.LogOut();
		}
		OnLogoutSuccess();
	}

	public override void CreateRoleSuccess(string uid)
	{
		BDASignalHelper.Instance.SendPlayerRegister(uid);
	}

	public override void OrderGoods(OrderData order)
	{
		base.OrderGoods(order);
		string customInfo = order.gameOrderId + ";" + order.serverId + ";" + order.userId + ";" + Startup.buildConfig.productId + ";" + order.purchaseId + ";" + Startup.buildConfig.version;
		string deliverUrl = "https://yanmie.trinitygears-perimeter.com:5660/rpc/pay_wmsdk.callback";
		WMSDK.Pay(order.serverId, order.userId, order.purchaseId, float.Parse(order.price), order.title, customInfo, deliverUrl, OnPayComplete);
	}

	private void OnPayComplete(string customInfo, int errcode, string uid)
	{
		if (errcode == 0)
		{
			string text = WebUtility.UrlDecode(customInfo);
			string[] array = text.Split(';');
			string key = array[4];
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicGoodsConfig.get_Item(key);
			string text2 = readOnlyDictionary.get_Item("name");
			string text3 = readOnlyDictionary.get_Item("real_money_discount_price");
			int num = (int)(float.Parse(text3) * 100f);
			Debug.Log("购买商品：【" + text2 + "】，价格：【" + text3 + "】，ios支付返回码：" + errcode);
			BDASignalHelper.Instance.SendPlayerPurchase(num.ToString());
		}
	}

	private void DoAppleLogin(OnLogon3rdSuccess fSuccess, CallBackString fFailed)
	{
		try
		{
			WMSDK_Apple.DoLogin((string err, string uid3rd, string displayName) =>
			{
				if (!string.IsNullOrEmpty(err))
				{
					fFailed(err);
				}
				else
				{
					fSuccess(uid3rd, displayName, string.Empty);
				}
			});
		}
		catch (Exception ex)
		{
			fFailed(ex.Message);
		}
	}

	private void DoGameCenterLogin(OnLogon3rdSuccess fSuccess, CallBackString fFailed)
	{
		Social.localUser.Authenticate((bool success) =>
		{
			if (success)
			{
				fSuccess(Social.localUser.id, Social.localUser.userName, string.Empty);
			}
			else
			{
				fFailed("GameCenter Login Failed");
			}
		});
	}
}
