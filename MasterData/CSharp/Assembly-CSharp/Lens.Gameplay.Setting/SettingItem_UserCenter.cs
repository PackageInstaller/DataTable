using System;
using MJUnionSDK;

namespace Lens.Gameplay.Setting;

public class SettingItem_UserCenter : SettingItemButton
{
	public override void ApplyCommon()
	{
		MJSDKManager.ShowUserCenter();
	}

	public override bool GetCanShow()
	{
		return MJSDKManager.HaveUserCenter();
	}

	public override void GetCanShowAsync(Action<bool> callback)
	{
		callback?.Invoke(MJSDKManager.HaveUserCenter());
	}
}
