using System.Collections.Generic;
using CSnap.CPURaster;
using CSnap.Core;
using CSnap.Gameplay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class EntityCPURasterSystem : MonoReactiveSystemBase<Game>, ITearDownSystem, ISystem
{
	protected override void OnCreate()
	{
		IAnyOfMatcher matcher = Matcher.AnyOfTags(1001, 1003);
		IGroup obj = GetContext<Game>().GetGroup(matcher);
		monitors += obj.OnAdded(OnEntityAdd);
		monitors += obj.OnRemoved(OnEntityRemove);
	}

	public void TearDown()
	{
		if (Application.isPlaying)
		{
			monitors.Clear();
		}
	}

	private void OnEntityAdd(List<Entity> entities)
	{
		World world = GetWorld();
		if (world == null || world.WorldState != EWorldState.Running)
		{
			return;
		}
		foreach (Entity entity in entities)
		{
			if (entity != null && !entity.IsAutonomousEntity(world))
			{
				TPSBaseEntityActor entityActor = entity.GetEntityActor<TPSBaseEntityActor>();
				if (!(entityActor == null) && entityActor is ICPURasterDynamicOccludee testObj && GameEntryIni.ENABLE_CPURASTER)
				{
					CPURasterizer.Instance.RegisterDynamicOccludee(testObj);
				}
			}
		}
	}

	private void OnEntityRemove(List<Entity> entities)
	{
		if (GetWorld() == null)
		{
			return;
		}
		foreach (Entity entity in entities)
		{
			if (entity != null && entity.GetEntityActor<TPSBaseEntityActor>() is ICPURasterDynamicOccludee testObj && GameEntryIni.ENABLE_CPURASTER)
			{
				CPURasterizer.Instance.UnregisterDynamicOccludee(testObj);
			}
		}
	}
}
