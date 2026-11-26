using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class RangeFilterTypeToEnemy : FilterTypeBase
{
	public List<int> enemyTypeList = new List<int>();

	protected override ERangeFilterType OnGetFilterType()
	{
		return ERangeFilterType.EObjType;
	}
}
