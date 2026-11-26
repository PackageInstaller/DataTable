using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class RangeFilterTypeToSpawnerId : FilterTypeBase
{
	public List<int> spawnerIdList = new List<int>();

	protected override ERangeFilterType OnGetFilterType()
	{
		return ERangeFilterType.ESpawnerId;
	}
}
