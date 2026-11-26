using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_CameraDirectionAssist : SettingItemBoolean
{
	public override void ApplyCommon()
	{
		CameraManager.OpenCameraDirectionAssist = value;
	}
}
