using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[TargetFilter(EFilterType.TeamRoleFilter)]
public class TargetFilter_TeamRole : TargetFilterBase
{
	public bool bIsIgnoreConditionEntity;

	public int ChoseType;

	public override void Init(World world, TargetFilterConfig filterConfig)
	{
		base.Init(world, filterConfig);
		bIsIgnoreConditionEntity = filterConfig.ParamD.Count > 0 && filterConfig.ParamD[0] == 1;
		ChoseType = ((filterConfig.ParamA.Count > 0) ? filterConfig.ParamA[0] : 2);
	}

	protected override void OnFilterTarget(World world, TargetFilterContext context)
	{
		ResultList.Clear();
		Entity entity = world.GetEntity(context.ConditionEntityID);
		if (entity == null || !entity.HasTag(1001))
		{
			return;
		}
		uint playerEntityId = entity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId;
		Entity entity2 = world.GetEntity(playerEntityId);
		if (entity2 == null)
		{
			return;
		}
		PlayerRoleComponent component = entity2.GetComponent<PlayerRoleComponent, Game>();
		for (int i = 0; i < component.RoleEntityIds.Count; i++)
		{
			uint num = component.RoleEntityIds.get_Item(i);
			if (bIsIgnoreConditionEntity && num == context.ConditionEntityID)
			{
				continue;
			}
			Entity entity3 = world.GetEntity(num);
			if (entity3 == null)
			{
				continue;
			}
			if (ChoseType == 2)
			{
				ResultList.Add(entity3);
			}
			else if (ChoseType == 1)
			{
				if (!entity3.HasTag(46))
				{
					ResultList.Add(entity3);
				}
			}
			else if (ChoseType == 2 && entity3.HasTag(46))
			{
				ResultList.Add(entity3);
			}
		}
	}

	protected override void OnFilterTargetFromList(World world, List<Entity> entities, TargetFilterContext context)
	{
		OnFilterTarget(world, context);
		for (int num = ResultList.Count - 1; num >= 0; num--)
		{
			if (!entities.Contains(ResultList[num]))
			{
				ResultList.RemoveAt(num);
			}
		}
	}

	protected override void OnFilterTargetFromList(World world, Entity[] entities, TargetFilterContext context)
	{
		OnFilterTarget(world, context);
		for (int num = ResultList.Count - 1; num >= 0; num--)
		{
			if (!Enumerable.Contains(entities, ResultList[num]))
			{
				ResultList.RemoveAt(num);
			}
		}
	}

	public override void OnReset()
	{
	}
}
