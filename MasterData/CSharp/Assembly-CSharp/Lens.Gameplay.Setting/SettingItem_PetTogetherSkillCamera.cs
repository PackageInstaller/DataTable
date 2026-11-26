using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_PetTogetherSkillCamera : SettingItemBoolean
{
	public override void ApplyCommon()
	{
		CameraManager.petTogetherSkillIgnore = !value;
	}
}
