using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Units.World;

public interface IWorldUnitSubTypeManager
{
	void TryCreateBriefItem(int worldMapId, AOIWorldMapOverrideData overrideData);

	void TryRemove(int worldMapId);

	bool TryGetEntity(int worldMapId, out EntityHandle handle);

	bool TryGetUnit(int worldMapId, out WorldUnit npcUnit);

	bool IsWorldMapExist(int worldMapId);

	void ClearUnits();
}
