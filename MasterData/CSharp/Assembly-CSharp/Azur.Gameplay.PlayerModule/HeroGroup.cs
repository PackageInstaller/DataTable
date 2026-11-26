using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.PlayerModule;

public class HeroGroup
{
	public long heroGuid;

	public int index = -1;

	public int heroEntityId;

	public int petEntityId;

	public HeroCreateData createData;

	public void Clear()
	{
		heroGuid = 0L;
		index = -1;
		ClassManager.Free(createData);
		createData = null;
		if (heroEntityId != 0)
		{
			EntityManager.RemoveEntityWithEntityId(heroEntityId);
			heroEntityId = 0;
		}
		if (petEntityId != 0)
		{
			EntityManager.RemoveEntityWithEntityId(petEntityId);
			petEntityId = 0;
		}
	}
}
