using System;
using UnityEngine;

public class LoginOrigin_HMT_IOS : LoginBase
{
	public override void InitSDK(CallBackCommon callback)
	{
		_platForm = "HMT_IOS";
		_use3rdUI = true;
		_showUserCenterInMenu = false;
		WMSDK.Init("10511", "tw");
		WMSDK_Facebook.InitFacebook(null);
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
			if (loginType != LoginType.Email && loginType != LoginType.Facebook && loginType != LoginType.Apple && loginType != LoginType.Guest && loginType != LoginType.GameCenter)
			{
				return;
			}
			LoginBase.inst.loginType = loginType;
			switch (loginType)
			{
			case LoginType.Apple:
				DoAppleLogin(fSuccess, fFailed);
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
			case LoginType.GameCenter:
				DoGameCenterLogin(fSuccess, fFailed);
				break;
			case LoginType.Google:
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

	public override void OrderGoods(OrderData order)
	{
		base.OrderGoods(order);
		string customInfo = order.gameOrderId + ";" + order.serverId + ";" + order.userId + ";" + Startup.buildConfig.productId + ";" + order.purchaseId + ";" + Startup.buildConfig.version;
		string deliverUrl = "https://yanmie.trinitygears-perimeter.com:5660/rpc/pay_wmsdk.callback";
		WMSDK.Pay(order.serverId, order.userId, order.purchaseId, float.Parse(order.price), order.title, customInfo, deliverUrl);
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
