using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public class GameplayTagUtil
{
	public static void AddPlayerGameplayTag(string tag)
	{
		(EntityManager.MainPlayer?.GetEntity<PlayerEntity>())?.data.gameplayTagContainer.AddTag(tag);
	}

	public static void RemovePlayerGameplayTag(string tag)
	{
		(EntityManager.MainPlayer?.GetEntity<PlayerEntity>())?.data.gameplayTagContainer.RemoveTag(tag);
	}
}
