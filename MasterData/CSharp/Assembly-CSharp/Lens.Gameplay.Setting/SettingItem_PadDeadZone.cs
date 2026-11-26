using System.Collections.Generic;
using Lens.Framework.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_PadDeadZone : SettingItemSliderInt
{
	private const float PAD_DEADZONE_MAX = 0.5f;

	public override void ApplyCommon()
	{
		List<int> optionPara = Config.optionPara2;
		int num = optionPara.get_Item(0);
		int num2 = optionPara.get_Item(1) - num;
		InputManager.SetPadDeadZoneValue((num2 == 0) ? 0f : (0.5f / (float)num2 * (float)value));
	}
}
