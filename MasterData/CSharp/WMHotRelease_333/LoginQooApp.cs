using System.Collections.Generic;
using UnityEngine;

public class LoginQooApp : LoginBase
{
	private string _loadingId = string.Empty;

	private OnLogon3rdSuccess _fSuccess;

	private CallBackString _fFailed;

	public override void InitSDK(CallBackCommon callback)
	{
		WMSDK.Init("1053", "tw");
		_platForm = "HMT_ANDROID_QOO";
		_use3rdUI = true;
		_showUserCenterInMenu = false;
		callback(null, null);
	}

	public override void Login3rd(bool isReEnter, bool isSwitch, OnLogon3rdSuccess fSuccess, CallBackString fFailed, CallBackVoid fCancel, LoginType loginType)
	{
		_fSuccess = fSuccess;
		_fFailed = fFailed;
		if (isSwitch)
		{
			LogOut3rd();
		}
		if (isReEnter && !string.IsNullOrEmpty(UserId3rd))
		{
			fSuccess(UserId3rd, Cookie.GetPublic("Nickname3rd", string.Empty), string.Empty);
			return;
		}
		if (loginType != LoginType.Qoo && loginType != LoginType.Guest && loginType != LoginType.Email)
		{
			Debug.LogError("2222:" + loginType);
			return;
		}
		LoginBase.inst.loginType = loginType;
		switch (loginType)
		{
		case LoginType.Qoo:
			QooLogin();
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
			if (LoginBase.inst.LoginBaseWaitUUID != null)
			{
				AlertManager.HideLoading(LoginBase.inst.LoginBaseWaitUUID);
			}
			GuestLogin(fSuccess, fFailed);
			break;
		}
	}

	private void GuestLogin(OnLogon3rdSuccess fSuccess, CallBackString fFailed)
	{
		string text = WMUtilDeviceId.Get();
		fSuccess(text, text, string.Empty);
	}

	public void QooLogin()
	{
		if (LoginBase.inst.LoginBaseWaitUUID != null)
		{
			AlertManager.HideLoading(LoginBase.inst.LoginBaseWaitUUID);
		}
		_loadingId = AlertManager.ShowLoading();
		IAPHelper.Instance.QooLogin(QooAppCallBackSuccess, QooAppCallBackFailed);
	}

	private void QooAppCallBackSuccess(string json)
	{
		if (!string.IsNullOrEmpty(_loadingId))
		{
			AlertManager.HideLoading(_loadingId);
			_loadingId = string.Empty;
		}
		Dictionary<string, object> dictionary = WMJson.Deserialize(json) as Dictionary<string, object>;
		if (!dictionary.ContainsKey("message") || dictionary.get_Item("message").ToString() != "success")
		{
			Debug.LogError("不存在message或者message不为success");
			return;
		}
		Dictionary<string, object> dictionary2 = dictionary.get_Item("data") as Dictionary<string, object>;
		string text = dictionary2.get_Item("user_id").ToString();
		_fSuccess(text, text, string.Empty);
	}

	private void QooAppCallBackFailed(string json)
	{
		if (!string.IsNullOrEmpty(_loadingId))
		{
			AlertManager.HideLoading(_loadingId);
			_loadingId = string.Empty;
		}
		LoginBase.inst.loginType = LoginType.Guest;
		Debug.LogError("Qoo登录错误：" + json);
	}

	private void QooPurchaseCallBackSuccess(string json)
	{
	}

	private void QooPurchaseCallBackFailed(string json)
	{
	}

	public override void LogOut3rd()
	{
		if (loginType == LoginType.Qoo)
		{
			IAPHelper.Instance.QooLogoout();
		}
		OnLogoutSuccess();
	}

	public override void ChangeUser(OnLogon3rdSuccess fSuccess, CallBackString fFailed)
	{
	}

	public override void OrderGoods(OrderData orderData)
	{
		base.OrderGoods(orderData);
		if (LoginHelper.IsQoo() && LoginBase.inst.loginType == LoginType.Qoo)
		{
			Debug.LogError("purchaseId:" + orderData.purchaseId);
			Debug.LogError("gameOrderId:" + orderData.gameOrderId);
			string userID = orderData.gameOrderId + ";" + orderData.serverId + ";" + orderData.userId + ";" + LoginBase.inst.lastLoginRst.product_id_first + ";" + orderData.purchaseId + ";" + Startup.buildConfig.version;
			IAPHelper.Instance.QooPurchase(orderData.purchaseId, orderData.gameOrderId, userID, QooPurchaseCallBackSuccess, QooPurchaseCallBackFailed);
		}
	}
}
