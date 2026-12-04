using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class RoleVisualReactiveSystem : ReactiveSystemBase<Game>
{
	private IMatcher matcher = Matcher.AllOf(ComponentIndex<Game, RoleAvatarStateComponent>.value).AnyOfTags(1001);

	protected override void OnCreate()
	{
		IGroup obj = GetContext<Game>().GetGroup(matcher);
		monitors += obj.OnAdded(ProcessRoleVisualOnAdd);
		monitors += obj.OnModified(ProcessRoleVisualOnModified);
	}

	protected void ProcessRoleVisualOnAdd(List<Entity> entities)
	{
		ProcessRoleVisual(entities, needCheck: false);
	}

	protected void ProcessRoleVisualOnModified(List<Entity> entities)
	{
		ProcessRoleVisual(entities, needCheck: true);
	}

	protected void ProcessRoleVisual(List<Entity> entities, bool needCheck)
	{
		for (int i = 0; i < entities.Count; i++)
		{
			Entity entity = entities[i];
			if (entity == null)
			{
				continue;
			}
			RoleAvatarStateComponent component = entity.GetComponent<RoleAvatarStateComponent, Game>();
			if (component != null)
			{
				bool flag = component.visualState == 1;
				if (!needCheck || component.currentVisualState != flag)
				{
					component.currentVisualState = flag;
					(entity.GetEntityActor<IEntityActor>() as ITransformView)?.SetVisual(flag);
					MoveUtil.SetIsGroundTrue(entity);
				}
			}
		}
	}

	protected override void OnExecute()
	{
		World world = GetWorld();
		Entity[] entities = m_Context.GetEntities(matcher);
		if (entities.Length != 0)
		{
			GamePlayStaticUtils.GetKillDissolveConfig(world, out var delay, out var duration);
			if (delay < 0f || duration < 0f)
			{
				return;
			}
		}
		foreach (Entity entity in entities)
		{
			if (entity != null)
			{
				RoleAvatarStateComponent component = entity.GetComponent<RoleAvatarStateComponent, Game>();
				if (component.HideTime > 0f && component.HideTime <= world.CommandFrameTime)
				{
					component.extendVisualState = 0;
					component.HideTime = 0f;
					entity.ModifyComponent<RoleAvatarStateComponent, Game>(1);
				}
			}
		}
	}
}
