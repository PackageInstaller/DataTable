using Azur.Gameplay.Task;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Setting;

public class SettingItem_GuideLine : SettingItemOptionInt
{
	public override void ApplyCommon()
	{
		AzurWorld.traceMgr.settings = (ETraceEffectSettings)value;
	}
}
