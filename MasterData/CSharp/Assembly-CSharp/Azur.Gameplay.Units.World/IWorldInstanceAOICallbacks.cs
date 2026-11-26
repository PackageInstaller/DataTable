using Azur.Gameplay.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Units.World;

public interface IWorldInstanceAOICallbacks
{
	void OnPreWorldInstanceCreate();

	void OnEntity2VAT(EntityHandle entityHandle, VATInstance vatInstance);

	void OnVAT2Entity(EntityHandle entityHandle, VATInstance vatInstance);

	void OnAOILevelChange(EAOILevel level);
}
