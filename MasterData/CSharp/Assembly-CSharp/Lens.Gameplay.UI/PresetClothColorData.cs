using System.Collections.Generic;

namespace Lens.Gameplay.UI;

public struct PresetClothColorData
{
	public int clothId;

	public List<(uint index, uint colorId)> colors;
}
