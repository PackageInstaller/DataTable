using System;

namespace Lens.Gameplay.UI;

public class PartColorDataConfig : ColorSelectDataConfig
{
	public int regionIdx { get; private set; }

	public int colorId { get; private set; }

	public string colorStr { get; private set; }

	public PartColorDataConfig(int type, int regionIdx, int index, int colorId, string colorStr, Action<int, int> clickCb)
	{
		base.type = type;
		base.index = index;
		this.regionIdx = regionIdx;
		this.colorId = colorId;
		this.colorStr = colorStr;
		base.clickCb = clickCb;
		getIsRegionColor = () => true;
	}
}
