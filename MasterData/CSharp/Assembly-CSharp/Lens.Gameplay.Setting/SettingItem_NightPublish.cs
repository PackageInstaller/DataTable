using Lens.Framework.Core;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_NightPublish : SettingItemBoolean
{
	public override void ApplyCommon()
	{
		Singleton<AppMessageFeedManager>.Instance.enableNightPublish = value;
	}
}
