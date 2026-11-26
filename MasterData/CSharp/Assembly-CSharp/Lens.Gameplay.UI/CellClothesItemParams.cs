using System.Collections.Generic;

namespace Lens.Gameplay.UI;

public class CellClothesItemParams
{
	public int clothingId;

	public int typeId;

	public string clothingName;

	public string iconPath;

	public bool isClicked;

	public bool isSelected;

	public bool isUnlocked;

	public bool isEquipped;

	public string description;

	public string detail;

	public int way;

	public string wayDesc;

	public int order;

	public List<int> color;

	public int colorIndex;

	public int colorPresetIndex = -1;

	public int stockingIndex = -1;

	public int appearAnimIndex = -1;
}
