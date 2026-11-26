using System.Collections.Generic;
using AK.Wwise;

namespace Lens.Gameplay.Setting;

public class SettingItem_PadVibrationIntensity : SettingItemSliderInt
{
	private const float VOLUME_MAX = 100f;

	public override void ApplyCommon()
	{
		List<int> optionPara = Config.optionPara2;
		int num = optionPara.get_Item(0);
		int num2 = optionPara.get_Item(1) - num;
		float volume = ((num2 == 0) ? 0f : (100f / (float)num2 * (float)value));
		AudioManager.SetRTPCValue("RTPC_Motion", volume, 0uL);
	}
}
