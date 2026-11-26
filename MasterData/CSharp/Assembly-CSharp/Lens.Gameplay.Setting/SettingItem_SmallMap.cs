using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Setting;

public class SettingItem_SmallMap : SettingItemOptionInt
{
	public override void ApplyCommon()
	{
		AzurWorld.MapMgr.RefreshIsLockMap();
	}
}
