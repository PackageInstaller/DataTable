namespace Azur.Gameplay.SortFilter;

public readonly struct SortFilterIdentity(int itemType, int itemId, long guid)
{
	public readonly int ItemType = itemType;

	public readonly int ItemId = itemId;

	public readonly long Guid = guid;
}
