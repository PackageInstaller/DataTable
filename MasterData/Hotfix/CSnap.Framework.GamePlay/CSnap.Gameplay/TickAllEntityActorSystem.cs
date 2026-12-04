using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CSnap.Gameplay;

public class TickAllEntityActorSystem : SystemBase, IInitializeSystem, ISystem, IMonoUpdateSystem, IExecuteSystem, INetExecuteSystem
{
	private World world;

	public void Initialize()
	{
		_ = world;
		world = GetWorld();
	}

	public void MonoUpdate(float deltaTime)
	{
		TryInitWwrld();
		List<IEntityActor> list = world?.GetAllEntityActor();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			IEntityActor entityActor = list.get_Item(i);
			if (entityActor != null && entityActor.ActorEnabled && entityActor.CanTick() && entityActor is EntityActor entityActor2)
			{
				entityActor2.MonoUpdate(deltaTime);
			}
		}
	}

	private void TryInitWwrld()
	{
		if (world == null)
		{
			world = GetWorld();
		}
	}

	public void Execute()
	{
		TryInitWwrld();
		List<IEntityActor> list = world?.GetAllEntityActor();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			IEntityActor entityActor = list.get_Item(i);
			if (entityActor != null && entityActor.ActorEnabled && entityActor is EntityActor { IsExecute: not false } entityActor2)
			{
				entityActor2.Execute();
			}
		}
	}

	public void NetExecute()
	{
		TryInitWwrld();
		List<IEntityActor> list = world?.GetAllEntityActor();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			IEntityActor entityActor = list.get_Item(i);
			if (entityActor != null && entityActor.ActorEnabled && entityActor is EntityActor { IsExecute: not false } entityActor2)
			{
				entityActor2.NetExecute();
			}
		}
	}
}
