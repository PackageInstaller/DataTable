using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_BreakCamera : SettingItemBoolean
{
	public override void ApplyCommon()
	{
		CameraManager.breakIgnore = !value;
	}
}
