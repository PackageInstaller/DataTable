using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageClothesPresetSaveParams : UIOptions
{
	public List<string> editingChannelColors;

	public Dictionary<int, PresetClothColorData> presetDict;

	public int clothId;

	public bool isMale;

	public Action<int> onConfirm;

	public override void OnReset()
	{
		base.OnReset();
		editingChannelColors = null;
		presetDict = null;
		isMale = false;
		onConfirm = null;
	}
}
