using Azur.Gameplay.Units.World;

namespace Lens.Gameplay.Modules.Azur;

public struct PlayableObjectEntityCreateData
{
	public int unitId;

	public WorldInstanceCreationData worldInstanceCreationData;

	public IPlayableObjectEntityCallbacks callbacks;
}
