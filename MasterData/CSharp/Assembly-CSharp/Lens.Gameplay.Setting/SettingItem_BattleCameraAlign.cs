using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_BattleCameraAlign : SettingItemBoolean
{
	public override void ApplyCommon()
	{
		CameraManager.resetIgnore = !value;
	}
}
