using System;

namespace Lens.Gameplay.UI;

public class PresetColorDataConfig : ColorSelectDataConfig
{
	public int presetId { get; private set; }

	public PresetColorDataConfig(int type, int index, int presetId, Action<int, int> clickCb)
	{
		base.type = type;
		base.index = index;
		this.presetId = presetId;
		base.clickCb = clickCb;
		getIsPresetColor = () => true;
	}
}
