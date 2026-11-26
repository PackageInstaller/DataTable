using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_PetSkillAnim : SettingItemBoolean
{
	public override void ApplyCommon()
	{
		base.ApplyCommon();
		CameraManager.pettimelineIgnore = !value;
	}
}
