using System;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class StatisticalRoleStateSystem : ExecuteSystemBase<Game>
{
	private float lastFrame;

	public StatisticalRoleStateSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AnyOfTags(1001);
	}

	public override void Execute()
	{
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		GameStaticsDetailComponent singletonComponent = GetWorld().GetSingletonComponent<GameStaticsDetailComponent>();
		float commandFrameTime = GetWorld().CommandFrameTime;
		Entity[] array = entities;
		foreach (Entity entity in array)
		{
			if (!entity.HasTag(46))
			{
				continue;
			}
			RoleStatisDetail roleStatisDetail = singletonComponent.TryGetRoleStatisDetail(entity.ID);
			if (roleStatisDetail.StartUseTime == 0f)
			{
				if (PawnUtil.IsAlive(entity))
				{
					roleStatisDetail.StartUseTime = commandFrameTime;
				}
				return;
			}
			float num = MathF.Max(lastFrame, roleStatisDetail.StartUseTime);
			float num2 = commandFrameTime - num;
			roleStatisDetail.TotalUseTime += num2;
			if (PawnUtil.IsAlive(entity))
			{
				roleStatisDetail.TotalLifeSpanTime += num2;
			}
			else
			{
				roleStatisDetail.TotalDeadSpanTime += num2;
			}
		}
		lastFrame = commandFrameTime;
	}
}
