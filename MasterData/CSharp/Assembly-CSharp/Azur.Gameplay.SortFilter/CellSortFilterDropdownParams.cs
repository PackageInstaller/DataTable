using System;

namespace Azur.Gameplay.SortFilter;

public class CellSortFilterDropdownParams
{
	public int key;

	public string name = string.Empty;

	public bool sel;

	public bool showLine = true;

	public bool selectable = true;

	public Action<int> onClickSelect;

	public bool lockState;
}
