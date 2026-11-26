using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Units.World;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur;

public interface ILoadPriorityAccessor
{
	LoadPriority loadPriority { get; }

	IDynamicLoadPriorityProvider dynamicLoadPriorityProvider { get; }

	LoadPriority GetFinalLoadPriority(float aoiDistance = -1f)
	{
		LoadPriority result = this.loadPriority;
		if (dynamicLoadPriorityProvider != null && dynamicLoadPriorityProvider.TryGetDynamicLoadPriority(out var loadPriority))
		{
			result = loadPriority;
		}
		if (aoiDistance >= 0f)
		{
			result = AssetLoadPriority.GetDynamicObjectLoadPriority(result, aoiDistance);
		}
		return result;
	}
}
