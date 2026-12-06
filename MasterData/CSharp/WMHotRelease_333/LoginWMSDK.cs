public class LoginWMSDK : LoginBase
{
	public override void InitSDK(CallBackCommon callback)
	{
		_platForm = "WMSDK";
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
		LoginBase.inst.loginType = loginType;
		WMSDK.Logon(isSwitch, (int errcode, string errmsg, string uid) =>
		{
			switch (errcode)
			{
			case 1001:
				fFailed(string.Empty);
				break;
			default:
				fFailed(errmsg);
				break;
			case 0:
				fSuccess(uid, uid, string.Empty);
				break;
			}
		}, () =>
		{
			OnLogoutSuccess();
		});
	}

	public override void LogOut3rd()
	{
		WMSDK.Logout();
	}

	public override void OrderGoods(OrderData order)
	{
		base.OrderGoods(order);
		string customInfo = order.gameOrderId + ";" + order.serverId + ";" + order.userId + ";" + LoginBase.inst.lastLoginRst.product_id_first + ";" + order.purchaseId + ";" + Startup.buildConfig.version;
		string empty = string.Empty;
		WMSDK.Pay(order.serverId, order.userId, order.purchaseId, float.Parse(order.price), order.title, customInfo, empty);
	}
}
