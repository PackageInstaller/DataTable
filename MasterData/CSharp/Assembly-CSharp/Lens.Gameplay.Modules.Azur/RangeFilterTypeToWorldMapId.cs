using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class RangeFilterTypeToWorldMapId : FilterTypeBase
{
	public List<int> worldMapIdList = new List<int>();

	protected override ERangeFilterType OnGetFilterType()
	{
		return ERangeFilterType.EWorldMapId;
	}
}
