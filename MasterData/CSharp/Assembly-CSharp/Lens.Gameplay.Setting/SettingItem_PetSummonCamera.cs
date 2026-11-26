using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_PetSummonCamera : SettingItemBoolean
{
	public override void ApplyCommon()
	{
		CameraManager.petZhihuiIgnore = !value;
	}
}
