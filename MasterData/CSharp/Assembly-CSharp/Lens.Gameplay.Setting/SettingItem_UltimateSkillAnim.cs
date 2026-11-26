using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_UltimateSkillAnim : SettingItemBoolean
{
	public override void ApplyCommon()
	{
		CameraManager.herotimelineIgnore = !value;
	}
}
