using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_SwitchCamera : SettingItemBoolean
{
	public override void ApplyCommon()
	{
		CameraManager.switchFovTimelineIgnore = !value;
	}
}
