using Lens.Framework;
using NativeTrees;

namespace Lens.Gameplay.Modules.Azur;

public interface IAOIItem : IClass
{
	int GetSID();

	EAOILevel GetAOILevel();

	AABB2D GetBounds();

	void RefreshDataOnly(EAOILevel level, float dist2D, float dist3D, EAOIOutOfRangeReason reason);

	void RefreshOnDataChange();
}
