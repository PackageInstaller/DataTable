using System.Collections.Generic;

namespace Azur.Gameplay.SortFilter;

internal class SortFilterContext<T>
{
	public T OriginalItem;

	public int ItemType;

	public int ItemId;

	public long Guid;

	public Dictionary<int, SortValue> SortValues;

	public int FilterFailCount;

	public bool PassAllFilters()
	{
		return FilterFailCount == 0;
	}

	public void Reset()
	{
		SortValues.Clear();
		FilterFailCount = 0;
		OriginalItem = default;
	}

	public void SetIdentity(SortFilterIdentity identity)
	{
		ItemType = identity.ItemType;
		ItemId = identity.ItemId;
		Guid = identity.Guid;
	}
}
