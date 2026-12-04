using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

public class InteractManagerSystem : ExecuteSystemBase<Game>
{
	public InteractManagerSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(1009, 18);
	}

	public override void Execute()
	{
		base.Execute();
		World world = GetWorld();
		if (world != null)
		{
			InteractDestroyComponent singletonComponent = GetWorld().GetSingletonComponent<InteractDestroyComponent>();
			if (world.IsRunningClient())
			{
				QueueSpawnVFX(world, singletonComponent);
				return;
			}
			DoRealRemove(world, singletonComponent);
			QueueDestroyEntity(world, singletonComponent);
		}
	}

	private void DoRealRemove(World _world, InteractDestroyComponent _interactDestroyCom)
	{
		foreach (uint realDead in _interactDestroyCom.RealDeadList)
		{
			Entity entity = _world.GetEntity(realDead);
			if (entity != null && !_world.IsRunningClient())
			{
				_world.GetService<IMessageSystem>("MessageService").DoBroadCast(30000u, realDead);
				_world.DestroyEntity(entity);
			}
		}
		_interactDestroyCom.RealDeadList.Clear();
	}

	private void QueueDestroyEntity(World _world, InteractDestroyComponent _interactDestroyCom)
	{
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		uint commandFrame = _world.CommandFrame;
		List<uint> realDeadList = _interactDestroyCom.RealDeadList;
		foreach (KeyValuePair<uint, List<uint>> item in _interactDestroyCom.WaitDestroyDic)
		{
			if (commandFrame < item.Key)
			{
				continue;
			}
			for (int i = 0; i < item.Value.Count; i++)
			{
				uint num = item.Value[i];
				Entity entity = _world.GetEntity(num);
				if (entity != null)
				{
					(entity.GetEntityActor<IEntityActor>() as IInteractHandlerGetter).GetInteractHandler().OnDelayDeathEnd();
					realDeadList.Add(num);
				}
			}
			list.Add(item.Key);
		}
		foreach (uint item2 in list)
		{
			_interactDestroyCom.ReleaseFrameDestroy(item2);
		}
		CollectionPool<List<uint>, uint>.Release(list);
	}

	private void QueueSpawnVFX(World _world, InteractDestroyComponent _interactDestroyCom)
	{
		if (!_world.IsRunningClient())
		{
			return;
		}
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		uint commandFrame = _world.CommandFrame;
		foreach (KeyValuePair<uint, List<VFXBaseSpawnParam>> item in _interactDestroyCom.WaitVFXDic)
		{
			if (commandFrame >= item.Key)
			{
				for (int i = 0; i < item.Value.Count; i++)
				{
					VFXUtils.SpawnAsyncVFX(_world, item.Value[i]);
				}
				list.Add(item.Key);
			}
		}
		foreach (uint item2 in list)
		{
			_interactDestroyCom.ReleaseFrameVFX(item2);
		}
		CollectionPool<List<uint>, uint>.Release(list);
	}
}
