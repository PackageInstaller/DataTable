using System;
using System.Collections.Generic;

namespace Lens.Gameplay.UI;

public class SoulEssenceDecomposeData
{
	public int guid;

	public int itemType;

	public int itemId;

	public bool bLock;

	public string icon;

	public int quality;

	public int level;

	public int star;

	public List<int> sortValue;

	public bool bSelected;

	public bool waitDecompose;

	public Action<CellSoulEssenceDecomposeItem> OnCellSelectCallback;

	public Action<CellSoulEssenceDecomposeItem> OnCellDeselectCallback;

	public override int GetHashCode()
	{
		return guid;
	}
}
