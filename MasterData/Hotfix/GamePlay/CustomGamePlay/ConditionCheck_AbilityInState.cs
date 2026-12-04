using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[ConditionCheck(EConditionCheckType.CheckAbilityInState)]
public class ConditionCheck_AbilityInState : ConditionCheckBase
{
	private int condition_CheckLogic;

	private EAbilityPhaseInputType targetPhaseInputType;

	private List<int> paramB;

	private int checkType;

	private EGamePlayTagMatchType matchType;

	private int returnType;

	private EAbilityPhaseInputType checkInputType;

	protected override void OnInit(World world, ConditionCheckInitParam initParam)
	{
		condition_CheckLogic = initParam.CheckLogic;
		targetPhaseInputType = (EAbilityPhaseInputType)initParam.ParamB.GetByIndex(0);
		paramB = initParam.ParamB;
		checkType = initParam.ParamA.GetByIndex(0);
		matchType = (EGamePlayTagMatchType)initParam.ParamA.GetByIndex(1);
		returnType = initParam.ParamA.GetByIndex(2);
		checkInputType = (EAbilityPhaseInputType)initParam.ParamA.GetByIndex(3);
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
			EAbilityPhaseInputType abilityInputType = abilityBaseList[i].GetAbilityInputType();
			bool flag = (num == 0 && abilityInputType != checkInputType) || (num > 0 && abilityInputType == checkInputType);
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
		targetPhaseInputType = EAbilityPhaseInputType.Default;
		paramB = null;
		checkType = 0;
		matchType = EGamePlayTagMatchType.HasAny;
		returnType = 0;
		checkInputType = EAbilityPhaseInputType.Default;
	}
}
