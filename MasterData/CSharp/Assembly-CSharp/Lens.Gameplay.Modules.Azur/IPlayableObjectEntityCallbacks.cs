using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public interface IPlayableObjectEntityCallbacks
{
	void OnEntityCreateStart(int entityId);

	void OnEntityCreated(EntityHandle entityHandle);

	void OnBeforeEntityDestroy(EntityHandle entityHandle);

	void OnEntityDestroyed(int entityId);

	void OnAOILevelChange(EAOILevel level);
}
