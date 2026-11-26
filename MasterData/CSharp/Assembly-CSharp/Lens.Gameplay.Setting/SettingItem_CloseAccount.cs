using MJUnionSDK;

namespace Lens.Gameplay.Setting;

public class SettingItem_CloseAccount : SettingItemButton
{
	public override void ApplyCommon()
	{
		MJSDKManager.CloseAccount();
	}
}
