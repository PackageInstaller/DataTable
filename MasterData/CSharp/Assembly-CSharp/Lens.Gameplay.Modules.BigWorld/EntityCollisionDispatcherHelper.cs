using Azur.Gameplay.Log;
using Runtime.Collision;

namespace Lens.Gameplay.Modules.BigWorld;

public static class EntityCollisionDispatcherHelper
{
	public static ECollisionMask GetCollisionLayerFromEntityType(EEntityType entityType, bool logErrorWhenCantGet = false)
	{
		switch (entityType)
		{
		case EEntityType.Hero:
			return ECollisionMask.Hero;
		case EEntityType.ControllableEntity:
			return ECollisionMask.ControllableEntity;
		case EEntityType.NPC:
			return ECollisionMask.NPC;
		case EEntityType.Monster:
			return ECollisionMask.Monster;
		case EEntityType.PuzzleItem:
			return ECollisionMask.WorldItem;
		case EEntityType.Pet:
		case EEntityType.BigWorldPet:
		case EEntityType.HomePet:
			return ECollisionMask.Pet;
		default:
			if (logErrorWhenCantGet)
			{
				MJLog.LogError("CollisionDispatcher尚不支持目标entityType:{0}", entityType, ELogModule.Collider);
			}
			return ECollisionMask.None;
		}
	}
}
