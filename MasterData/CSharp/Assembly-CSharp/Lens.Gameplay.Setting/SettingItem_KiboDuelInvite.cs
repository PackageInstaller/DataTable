using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Setting;

public class SettingItem_KiboDuelInvite : SettingItemBoolean
{
	public override void ApplyCommon()
	{
		AzurWorld.KiboArenaSystemMgr.SetAllowKiboArenaInvite(value);
	}
}
