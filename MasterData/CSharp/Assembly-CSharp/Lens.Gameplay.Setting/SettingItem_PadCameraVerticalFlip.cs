using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_PadCameraVerticalFlip : SettingItemBoolean
{
	public override void ApplyCommon()
	{
		CameraManager.PadCameraVerticalFlip = value;
	}
}
