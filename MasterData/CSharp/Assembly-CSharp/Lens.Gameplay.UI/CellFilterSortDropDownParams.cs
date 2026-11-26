using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellFilterSortDropDownParams
{
	public int key;

	public string name = string.Empty;

	public bool sel;

	public bool selectable = true;

	public UnityAction<int> onClickSelect;
}
