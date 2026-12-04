using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[ConditionCheck(EConditionCheckType.CheckAbilityUsageCount)]
public class ConditionCheck_AbilityUsageCount : ConditionCheckBase
{
	private int condition_CheckLogic;

	private int checkType;

	private EGamePlayTagMatchType matchType;

	private int returnType;

	private int checkUsageNum;

	private List<int> paramB;

	protected override void OnInit(World world, ConditionCheckInitParam initParam)
	{
		condition_CheckLogic = initParam.CheckLogic;
		checkType = initParam.ParamA.GetByIndex(0);
		matchType = (EGamePlayTagMatchType)initParam.ParamA.GetByIndex(1);
		returnType = initParam.ParamA.GetByIndex(2);
		checkUsageNum = initParam.ParamA.GetByIndex(3);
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
			int usageCount = abilityBaseList[i].GetCDModule().GetUsageCount();
			bool flag = (num == 0 && usageCount == checkUsageNum) || (num == 1 && usageCount < checkUsageNum) || (num == 2 && usageCount > checkUsageNum);
			if (returnType == 0)
			{
				if (flag)
				{
					result = true;
					break;
				}
			}
			else if (!flag)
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
		checkUsageNum = 0;
		paramB = null;
	}
}
