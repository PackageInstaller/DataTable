using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class RangeFilterTypeToEnemyGroup : FilterTypeBase
{
	public List<int> worldMapIdList = new List<int>();

	protected override ERangeFilterType OnGetFilterType()
	{
		return ERangeFilterType.EGroup;
	}
}
