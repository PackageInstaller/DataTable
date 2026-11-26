using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_PadCameraHorizontalFlip : SettingItemBoolean
{
	public override void ApplyCommon()
	{
		CameraManager.PadCameraHorizontalFlip = value;
	}
}
