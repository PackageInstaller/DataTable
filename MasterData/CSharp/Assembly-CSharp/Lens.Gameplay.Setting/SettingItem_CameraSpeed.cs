using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_CameraSpeed : SettingItemSliderInt
{
	public override void ApplyCommon()
	{
		CameraManager.PlayLoadCameraSpeed();
	}
}
