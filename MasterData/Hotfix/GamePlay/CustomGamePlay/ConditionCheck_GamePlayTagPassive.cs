using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[ConditionCheck(EConditionCheckType.CheckGamePlayTagPassive)]
public class ConditionCheck_GamePlayTagPassive : ConditionCheckBase
{
	private int condition_CheckLogic;

	private List<int> gamePlayTagList;

	protected override void OnInit(World world, ConditionCheckInitParam initParam)
	{
		condition_CheckLogic = initParam.CheckLogic;
		gamePlayTagList = initParam.ParamA;
	}

	protected override bool OnCheckCondition(World world, uint targetId, ConditionCheckContext context, int depth)
	{
		int matchType = condition_CheckLogic;
		Entity entity = world.GetEntity(targetId);
		if (entity == null || entity.GetComponent<PassiveSkillComponent, Game>() == null)
		{
			return true;
		}
		GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		obj.AddTagListToContainer(world, gamePlayTagList);
		List<PassiveSkillBase> allSkillList = entity.GetComponent<PassiveSkillComponent, Game>().PassiveSkillComp.AllSkillList;
		for (int i = 0; i < allSkillList.Count; i++)
		{
			if (allSkillList[i].GetSkillCfg().PassiveGamePlayTagContainer.HasTagByMatchType(world, obj, (EGamePlayTagMatchType)matchType))
			{
				CommonObjectPool.Instance().RecycleToPool(ref obj);
				return true;
			}
		}
		CommonObjectPool.Instance().RecycleToPool(ref obj);
		return false;
	}

	protected override void OnReset()
	{
		condition_CheckLogic = 0;
		gamePlayTagList = null;
	}
}
