using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellSortFilterOptionParams : UIOptions
{
	public int index;

	public string name;

	public Action<int> OnClick;
}
