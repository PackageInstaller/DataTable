using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_SoftCamera : SettingItemSliderInt
{
	public override void ApplyCommon()
	{
		base.ApplyCommon();
		CameraManager.PlayLoadCameraSpeed();
	}
}
