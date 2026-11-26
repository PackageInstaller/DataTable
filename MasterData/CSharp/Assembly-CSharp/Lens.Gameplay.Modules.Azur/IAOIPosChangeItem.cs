using NativeTrees;

namespace Lens.Gameplay.Modules.Azur;

public interface IAOIPosChangeItem
{
	int GetSID();

	void RefreshPos();

	AABB2D GetBounds();

	void OnGameTimeChange();
}
