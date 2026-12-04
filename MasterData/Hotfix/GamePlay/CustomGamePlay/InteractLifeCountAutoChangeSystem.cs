using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class InteractLifeCountAutoChangeSystem : ExecuteSystemBase<Game>
{
	public InteractLifeCountAutoChangeSystem()
		: base((IMatcher)null)
	{
	}

	public override void Execute()
	{
		World world = GetWorld();
		if (world == null)
		{
			return;
		}
		InteractLifeCountSingleComponent singletonComponent = world.GetSingletonComponent<InteractLifeCountSingleComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		List<long> list = CollectionPool<List<long>, long>.Get();
		foreach (InteractLifeCountData lifeCountChange in singletonComponent.LifeCountChangeList)
		{
			if (lifeCountChange.ChangePerSec == 0)
			{
				continue;
			}
			float num = world.CommandFrameTime - lifeCountChange.LastChangeTime;
			if (!(num < 1f))
			{
				while (num > 1f)
				{
					num--;
					list.Add(lifeCountChange.EntityId);
					list.Add(lifeCountChange.ChangePerSec);
				}
			}
		}
		for (int i = 0; i < list.Count; i += 2)
		{
			Entity entity = world.GetEntity((uint)list[i]);
			if (entity != null)
			{
				PawnUtil.GetCombatActor<CombatActorInteract>(entity)?.ChangeLifeCount((int)list[i + 1]);
			}
		}
		CollectionPool<List<long>, long>.Release(list);
	}
}
