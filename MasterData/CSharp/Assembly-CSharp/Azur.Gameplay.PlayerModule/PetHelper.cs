using System;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.PlayerModule;

public static class PetHelper
{
	public static int CreatePetEntity(EntityManager.CreatePetData data, Action<EntityHandle> callback)
	{
		if (data.uid == 0L || data.configID == 0)
		{
			callback?.Invoke(null);
			return 0;
		}
		return EntityManager.CreatePetEntity(data, callback);
	}
}
