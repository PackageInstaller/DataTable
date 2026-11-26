using System;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public abstract class FilterTypeBase : FilterType
{
	public ERangeFilterType GetFilterType()
	{
		return OnGetFilterType();
	}

	protected abstract ERangeFilterType OnGetFilterType();
}
