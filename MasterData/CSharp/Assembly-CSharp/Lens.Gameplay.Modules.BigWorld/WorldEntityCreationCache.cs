using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

internal struct WorldEntityCreationCache
{
	public int entityId;

	public EWorldBasicType basicType;

	public WorldInstanceCreationData creationData;

	public PreloadComponent preloadComponent;
}
