using UnityEngine;

namespace Lens.Gameplay.UI;

public struct DungeonEntrustEntranceExInfoPosition(DungeonEntrustEntranceExInfoAnchor anchor, Vector2 offset)
{
	public DungeonEntrustEntranceExInfoAnchor anchor = anchor;

	public Vector2 offset = offset;
}
