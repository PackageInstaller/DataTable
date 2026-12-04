using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class EntityCullingGroupSystem : MonoReactiveSystemBase<Game>, ITearDownSystem, ISystem
{
	private CullingGroupManager _mgr;

	public const bool OpenCullingDebug = false;

	public EntityCullingGroupSystem()
	{
		Application.quitting += OnDispose;
	}

	~EntityCullingGroupSystem()
	{
		OnDispose();
	}

	protected override void OnCreate()
	{
		IAnyOfMatcher matcher = Matcher.AnyOfTags(1001, 1003);
		IGroup obj = GetContext<Game>().GetGroup(matcher);
		monitors += obj.OnAdded(OnEntityAdd);
		monitors += obj.OnRemoved(OnEntityRemove);
		_mgr = MonoSingleton<CullingGroupManager>.Instance;
		_mgr.SetupCullingGroup(CullingGroupType.Entity, Camera.main, Camera.main.transform);
	}

	public void TearDown()
	{
		if (Application.isPlaying)
		{
			monitors.Clear();
			_mgr.TearDownCullingGroup(CullingGroupType.Entity);
		}
	}

	private void OnDispose()
	{
		Application.quitting -= OnDispose;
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
				if (!(entityActor == null) && entityActor is ICullingGroup element)
				{
					_mgr.AddElement(element);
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
			if (entity != null)
			{
				_mgr.RemoveElement(CullingGroupType.Entity, (int)entity.ID);
				if (entity.GetEntityActor<TPSBaseEntityActor>() is ICullingGroup cullingGroup)
				{
					cullingGroup.ResetCullingState();
				}
			}
		}
	}
}
