using System.Collections.Generic;

namespace Azur.Gameplay.SortFilter;

public interface IFilterMatcher
{
	bool Match(int filterType, List<int> selectedIds, int itemId, long guid);
}
