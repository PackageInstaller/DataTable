public class LoginOverseaPC : LoginBase
{
	public CallBackString _fLoginFailed;

	public CallBackVoid _fCancel;

	public override void InitSDK(CallBackCommon callback)
	{
		WMSDK.Init("1052", "tw");
		_platForm = "HMT_PC";
		_use3rdUI = true;
		_showUserCenterInMenu = false;
		callback(null, null);
	}

	public override void Login3rd(bool isReEnter, bool isSwitch, OnLogon3rdSuccess fSuccess, CallBackString fFailed, CallBackVoid fCancel, LoginType loginType)
	{
		_fLoginFailed = fFailed;
		_fCancel = fCancel;
		if (isSwitch)
		{
			LogOut3rd();
		}
		if (isReEnter && !string.IsNullOrEmpty(UserId3rd))
		{
			fSuccess(UserId3rd, Cookie.GetPublic("Nickname3rd", string.Empty), string.Empty);
			return;
		}
		loginType = LoginType.Email;
		switch (loginType)
		{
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
		}
	}

	private void GuestLogin(OnLogon3rdSuccess fSuccess, CallBackString fFailed)
	{
		string text = WMUtilDeviceId.Get();
		fSuccess(text, text, string.Empty);
	}

	public override void LogOut3rd()
	{
		if (loginType == LoginType.Google)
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
		if (LoginHelper.IsGoogle())
		{
			Order order = new Order();
			order.gameOrderId = orderData.gameOrderId;
			order.serverId = orderData.serverId;
			order.userId = orderData.userId;
			order.purchaseId = orderData.purchaseId;
			order.title = orderData.title;
			order.price = orderData.price;
			string customInfo = order.gameOrderId + ";" + order.serverId + ";" + order.userId + ";" + LoginBase.inst.lastLoginRst.product_id_first + ";" + order.purchaseId + ";" + Startup.buildConfig.version;
			IAPHelper.Instance.Purchase(order.purchaseId, order, customInfo);
		}
	}
}
