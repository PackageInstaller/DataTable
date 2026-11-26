using NativeTrees;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemCreateCondPlayable : AOIItemCreateCondBase
{
	public override bool CanCreate(AOIItemBase itemBase, AABB2D checkBounds, out EAOIOutOfRangeReason reason)
	{
		return base.CanCreate(itemBase, checkBounds, out reason);
	}

	public override bool IsBelongs(AOIItemBase itemBase)
	{
		AOIItemPlayable aOIItemPlayable = itemBase as AOIItemPlayable;
		AOIItem_PlayableObject aOIItem_PlayableObject = itemBase as AOIItem_PlayableObject;
		EWorldObjectType? eWorldObjectType = itemBase?.GetObjectType();
		if (aOIItemPlayable == null && aOIItem_PlayableObject == null)
		{
			return eWorldObjectType == EWorldObjectType.PuzzleItem;
		}
		return true;
	}
}
