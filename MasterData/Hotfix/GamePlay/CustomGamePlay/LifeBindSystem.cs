using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class LifeBindSystem : ExecuteSystemBase<Game>
{
	public LifeBindSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(19);
	}

	public override void Execute()
	{
		HashSet<uint> frameDeadEntitySet = GetWorld().GetSingletonComponent<EntityInstanceComponent>().FrameDeadEntitySet;
		if (frameDeadEntitySet.Count == 0)
		{
			return;
		}
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		foreach (Entity entity in entities)
		{
			SummonedInstanceIdComponent component = entity.GetComponent<SummonedInstanceIdComponent>();
			if (component != null && component.MoveBindOther && frameDeadEntitySet.Contains(component.MoveBindOtherId))
			{
				entity.AddTag(17);
				entity.RemoveTag(19);
			}
		}
	}
}
