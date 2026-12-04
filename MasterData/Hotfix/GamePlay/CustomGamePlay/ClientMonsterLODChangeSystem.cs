using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ClientMonsterLODChangeSystem : ReactiveSystemBase<Game>
{
	protected override void OnCreate()
	{
		IGroup obj = GetContext<Game>().GetGroup(Matcher.AllOfTags(49));
		monitors += obj.OnAdded(OnActiveMonsterTagAdd);
		monitors += obj.OnRemoved(OnActiveMonsterTagRemove);
	}

	private void OnActiveMonsterTagRemove(List<Entity> entities)
	{
		for (int i = 0; i < entities.Count; i++)
		{
			if (entities[i].GetEntityActor<IEntityActor>() is IAnimatorProxy animatorProxy)
			{
				animatorProxy.ChangeAnimatorCullingMode(CAnimatorCullingMode.CullUpdateTransforms);
			}
		}
	}

	private void OnActiveMonsterTagAdd(List<Entity> entities)
	{
		for (int i = 0; i < entities.Count; i++)
		{
			if (entities[i].GetEntityActor<IEntityActor>() is IAnimatorProxy animatorProxy)
			{
				animatorProxy.ResetAnimatorCullingMode();
			}
		}
	}
}
