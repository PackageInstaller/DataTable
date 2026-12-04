using CSnap.Core;
using Entitas;

namespace CSnap.Gameplay;

public class CSnapEntityActorFactory : BaseEntityActorFactory
{
	protected override void DestroyEntityActor(World world, Entity entity, IEntityActor entityActor)
	{
		base.DestroyEntityActor(world, entity, entityActor);
	}

	protected override IEntityActor CreateEntityActor(World world, Entity entity)
	{
		return null;
	}
}
