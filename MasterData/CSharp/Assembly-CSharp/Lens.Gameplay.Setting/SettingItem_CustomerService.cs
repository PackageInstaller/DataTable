using System;
using Lens.Gameplay.UI.Util;
using MJUnionSDK;

namespace Lens.Gameplay.Setting;

public class SettingItem_CustomerService : SettingItemButton
{
	public override void ApplyCommon()
	{
		GameUtil.LogEvent("setup_cs");
		MJSDKManager.ShowCustomer();
	}

	public override bool GetCanShow()
	{
		return MJSDKManager.HaveCustomer();
	}

	public override void GetCanShowAsync(Action<bool> callback)
	{
		callback?.Invoke(MJSDKManager.HaveCustomer());
	}
}
