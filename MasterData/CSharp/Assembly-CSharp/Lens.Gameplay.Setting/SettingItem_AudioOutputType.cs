using AK.Wwise;
using Lens.Gameplay.Utility;

namespace Lens.Gameplay.Setting;

public class SettingItem_AudioOutputType : SettingItemOptionInt
{
	public override void ApplyCommon()
	{
		bool flag = value == 1;
		AudioManager.SetAudioOutputCheckStatus(flag);
		if (!flag)
		{
			AudioManager.SetAudioOutputType(SettingUtility.GetAudioOutputType(value));
		}
	}
}
