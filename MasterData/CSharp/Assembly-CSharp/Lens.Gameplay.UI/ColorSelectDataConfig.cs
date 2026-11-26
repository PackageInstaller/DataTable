using System;

namespace Lens.Gameplay.UI;

public abstract class ColorSelectDataConfig
{
	public Func<bool> getIsPresetColor = () => false;

	public Func<bool> getIsRegionColor = () => false;

	public int type { get; set; }

	public int index { get; set; }

	public Action<int, int> clickCb { get; set; }
}
