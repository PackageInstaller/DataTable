using System.Collections.Generic;
using AK.Wwise;

namespace Lens.Gameplay.Setting;

public class SettingItem_Bgm : SettingItemSliderInt
{
	public override void ApplyCommon()
	{
		List<int> optionPara = Config.optionPara2;
		float num = (float)value / (float)optionPara.get_Item(1);
		AudioManager.SetRTPCValue("RTPC_System_Volume_Music", num * 100f, 0uL);
	}
}
