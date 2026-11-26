using System;

namespace Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;

[Serializable]
public class TeamHeroData : KiboDuelSimulatorEntityData
{
	public override int GetEntityId()
	{
		if (playerEntityId == 0)
		{
			return 199001;
		}
		return playerEntityId;
	}
}
