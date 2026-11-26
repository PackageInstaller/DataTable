using System;

namespace Lens.Gameplay.Modules.Azur;

public struct PlayableUnitNodeCreateData
{
	public int id;

	public PlayableUnit unit;

	public int playableObjectId;

	public Action<int> onItemInRange;

	public Action<int> onItemOutOfRange;
}
