using System.Collections.Generic;
using AK.Wwise;
using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_GamepadSound : SettingItemSliderInt
{
	public override void ApplyCommon()
	{
		List<int> optionPara = Config.optionPara2;
		float num = (float)value / (float)optionPara.get_Item(1);
		AudioManager.SetRTPCValue("RTPC_Controller_Speaker", num * 100f, 0uL);
	}

	public override bool GetCanShow()
	{
		return InputManager.IsCurrentInputDevice(InputManager.EInputDeviceType.PS5);
	}
}
