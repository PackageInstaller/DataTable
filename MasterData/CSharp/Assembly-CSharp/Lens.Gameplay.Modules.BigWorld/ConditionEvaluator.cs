using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Gameplay.Utility;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

internal class ConditionEvaluator
{
	public static bool Evaluate(TTriggerElementParams.TriggerConditionType conditionType, EElementTriggerConditionType triggerConditionType, ConfigArray<ConfigTriggerElementCondition> conditionList, ElementTriggerDataBase triggerData, AliveData selfData, AliveData targetData, AliveData sourceData, List<EntityHandle> triggerTargetList, BaseElement element = null, List<int> formulaFunctionParams = null)
	{
		if (conditionList == null || conditionList.Count == 0)
		{
			if (triggerConditionType != EElementTriggerConditionType.AND)
			{
				return triggerConditionType == EElementTriggerConditionType.ANDNOT;
			}
			return true;
		}
		using (new ProfilerScopeName("CE.Evaluate.body"))
		{
			for (int i = 0; i < conditionList.Count; i++)
			{
				ConfigTriggerElementCondition condition = conditionList[i];
				bool flag = false;
				if (condition.conditionParam1 >= 5000)
				{
					using (new ProfilerScopeName("CE.Evaluate.formulaBranch"))
					{
						flag = BattleConfigManager.elementFormulaConfig.GetId(condition.conditionParam2).Calculate(element, formulaFunctionParams, selfData, targetData, sourceData) > 0f;
					}
				}
				else
				{
					using (new ProfilerScopeName("CE.Evaluate.factoryBranch"))
					{
						switch (conditionType)
						{
						case TTriggerElementParams.TriggerConditionType.Trigger:
							flag = ConditionFactory.CheckTriggerCondition(condition, triggerData, triggerTargetList);
							break;
						case TTriggerElementParams.TriggerConditionType.Time:
						case TTriggerElementParams.TriggerConditionType.Zero:
						case TTriggerElementParams.TriggerConditionType.Finish:
							flag = ConditionFactory.CheckNormalCondition(condition, triggerData, triggerTargetList);
							break;
						}
					}
				}
				using (new ProfilerScopeName("CE.Evaluate.logicSwitch"))
				{
					switch (triggerConditionType)
					{
					case EElementTriggerConditionType.AND:
						if (!flag)
						{
							return false;
						}
						break;
					case EElementTriggerConditionType.OR:
						if (flag)
						{
							return true;
						}
						break;
					case EElementTriggerConditionType.ORNOT:
						if (!flag)
						{
							return true;
						}
						break;
					case EElementTriggerConditionType.ANDNOT:
						if (flag)
						{
							return false;
						}
						break;
					}
				}
			}
			return triggerConditionType == EElementTriggerConditionType.AND || triggerConditionType == EElementTriggerConditionType.ANDNOT;
		}
	}
}
