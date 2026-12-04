using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[ConditionCheck(EConditionCheckType.CheckAbilityCD)]
public class ConditionCheck_AbilityCd : ConditionCheckBase
{
	private int condition_CheckLogic;

	private int checkType;

	private EGamePlayTagMatchType matchType;

	private int returnType;

	private List<int> paramB;

	protected override void OnInit(World world, ConditionCheckInitParam initParam)
	{
		condition_CheckLogic = initParam.CheckLogic;
		checkType = initParam.ParamA.GetByIndex(0);
		matchType = (EGamePlayTagMatchType)initParam.ParamA.GetByIndex(1);
		returnType = initParam.ParamA.GetByIndex(2);
		paramB = initParam.ParamB;
	}

	protected override bool OnCheckCondition(World world, uint targetId, ConditionCheckContext context, int depth)
	{
		int num = condition_CheckLogic;
		List<AbilityBase> abilityBaseList = CollectionPool<List<AbilityBase>, AbilityBase>.Get();
		if (!AbilityUtils.TryGetConditionCheckAbilityList(world, targetId, checkType, paramB, matchType, ref abilityBaseList))
		{
			CollectionPool<List<AbilityBase>, AbilityBase>.Release(abilityBaseList);
			return false;
		}
		if (abilityBaseList == null || abilityBaseList.Count == 0)
		{
			CollectionPool<List<AbilityBase>, AbilityBase>.Release(abilityBaseList);
			return false;
		}
		bool result = returnType == 1;
		for (int i = 0; i < abilityBaseList.Count; i++)
		{
			IAbilityCDModule cDModule = abilityBaseList[i].GetCDModule();
			bool flag = cDModule.GetPublicCDTime() > 0f || cDModule.GetRemainCDTime() > 0f;
			bool flag2 = (num == 0 && !flag) || ((num == 1) & flag);
			if (returnType == 0)
			{
				if (flag2)
				{
					result = true;
					break;
				}
			}
			else if (!flag2)
			{
				result = false;
				break;
			}
		}
		CollectionPool<List<AbilityBase>, AbilityBase>.Release(abilityBaseList);
		return result;
	}

	protected override void OnReset()
	{
		condition_CheckLogic = 0;
		checkType = 0;
		matchType = EGamePlayTagMatchType.HasAny;
		returnType = 0;
		paramB = null;
	}
}
