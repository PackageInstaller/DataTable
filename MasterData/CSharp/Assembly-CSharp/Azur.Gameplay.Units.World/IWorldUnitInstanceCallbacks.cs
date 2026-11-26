using Lens.Gameplay.Modules.Azur;
using YooAsset;

namespace Azur.Gameplay.Units.World;

public interface IWorldUnitInstanceCallbacks
{
	void OnItemGoInRange(IAOIItem item);

	void OnItemGoOutOfRange(IAOIItem item);

	void OnWorldInstanceCreated(IWorldInstance worldInstance);

	bool TryGetDynamicLoadPriority(out LoadPriority loadPriority);
}
