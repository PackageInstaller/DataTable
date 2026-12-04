using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ProcessRoleModelStateSystem : ExecuteSystemBase<Game>
{
	public ProcessRoleModelStateSystem()
		: base((IMatcher)Matcher.AllOfTags(46))
	{
	}

	public override void Execute()
	{
		World world = GetWorld();
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		foreach (Entity entity in entities)
		{
			if (entity != null)
			{
				RoleAvatarStateComponent component = entity.GetComponent<RoleAvatarStateComponent, Game>();
				if (component != null && component.ResetModelStateTime > 0f && component.ResetModelStateTime <= world.CommandFrameTime)
				{
					component.ModelState = 0;
					component.ResetModelStateTime = 0f;
					entity.ModifyComponent<RoleAvatarStateComponent, Game>(1);
				}
			}
		}
	}
}
