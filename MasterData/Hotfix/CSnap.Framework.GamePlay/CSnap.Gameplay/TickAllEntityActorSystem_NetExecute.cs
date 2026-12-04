using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CSnap.Gameplay;

public class TickAllEntityActorSystem_NetExecute : SystemBase, INetExecuteSystem, ISystem, IPreNetExecuteSystem, IPostNetExecuteSystem
{
	public void NetExecute()
	{
		List<IEntityActor> allEntityActor = GetWorld().GetAllEntityActor();
		for (int i = 0; i < allEntityActor.Count; i++)
		{
			IEntityActor entityActor = allEntityActor.get_Item(i);
			if (entityActor.ActorEnabled)
			{
				(entityActor as EntityActor)?.NetExecute();
			}
		}
	}

	public void PreNetExecute()
	{
		List<IEntityActor> allEntityActor = GetWorld().GetAllEntityActor();
		for (int i = 0; i < allEntityActor.Count; i++)
		{
			IEntityActor entityActor = allEntityActor.get_Item(i);
			if (entityActor.ActorEnabled)
			{
				(entityActor as EntityActor)?.PreNetExecute();
			}
		}
	}

	public void PostNetExecute()
	{
		List<IEntityActor> allEntityActor = GetWorld().GetAllEntityActor();
		for (int i = 0; i < allEntityActor.Count; i++)
		{
			IEntityActor entityActor = allEntityActor.get_Item(i);
			if (entityActor.ActorEnabled)
			{
				(entityActor as EntityActor)?.PostNetExecute();
			}
		}
	}
}
