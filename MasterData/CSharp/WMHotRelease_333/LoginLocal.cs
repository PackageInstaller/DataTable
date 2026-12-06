public class LoginLocal : LoginBase
{
	private OnLogon3rdSuccess _fLoginSuccess;

	private CallBackString _fLoginFailed;

	public override void InitSDK(CallBackCommon callback)
	{
		_platForm = "LOCAL";
		_use3rdUI = true;
		_showUserCenterInMenu = false;
		WMSDK.Init("1050", "cn");
		callback(null, null);
	}

	public override void Login3rd(bool isReEnter, bool isSwitch, OnLogon3rdSuccess fSuccess, CallBackString fFailed, CallBackVoid fCancel, LoginType loginType)
	{
		if (LoginBase.inst.LoginBaseWaitUUID != null)
		{
			AlertManager.HideLoading(LoginBase.inst.LoginBaseWaitUUID);
		}
		_fLoginSuccess = fSuccess;
		_fLoginFailed = fFailed;
		if (isSwitch)
		{
			Cookie.SetPublic("LOCAL_USER_NAME", string.Empty);
		}
		LoginBase.inst.loginType = loginType;
		string text = Cookie.GetPublic("LOCAL_USER_NAME", string.Empty);
		if (text == string.Empty)
		{
			text = WMUtils.UUID();
			Cookie.SetPublic("LOCAL_USER_NAME", text);
		}
		fSuccess(text, text, string.Empty);
	}

	public override void LogOut3rd()
	{
		OnLogoutSuccess();
	}

	public override void OrderGoods(OrderData order)
	{
		string customInfo = order.gameOrderId + ";" + order.serverId + ";" + order.userId + ";" + LoginBase.inst.lastLoginRst.product_id_first + ";" + order.purchaseId + ";" + Startup.buildConfig.version;
		string empty = string.Empty;
		WMSDK.Pay(order.serverId, order.userId, order.purchaseId, float.Parse(order.price), order.title, customInfo, empty);
	}
}
