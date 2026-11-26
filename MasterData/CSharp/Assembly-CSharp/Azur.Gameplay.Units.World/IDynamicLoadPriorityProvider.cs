using YooAsset;

namespace Azur.Gameplay.Units.World;

public interface IDynamicLoadPriorityProvider
{
	bool TryGetDynamicLoadPriority(out LoadPriority loadPriority);
}
