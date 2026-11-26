using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

internal static class ConditionFactory
{
	private static readonly Dictionary<EElementNormalFixedConditionType, IConditionChecker> s_NormalCheckers = new Dictionary<EElementNormalFixedConditionType, IConditionChecker>();

	private static readonly Dictionary<EElementTriggerFixedConditionType, IConditionChecker> s_TriggerCheckers = new Dictionary<EElementTriggerFixedConditionType, IConditionChecker>();

	private static bool s_Initialized;

	private static void Initialize()
	{
		if (!s_Initialized)
		{
			s_NormalCheckers.set_Item(EElementNormalFixedConditionType.HasElementId, (IConditionChecker)new HasElementIdChecker());
			s_NormalCheckers.set_Item(EElementNormalFixedConditionType.HasElementType, (IConditionChecker)new HasElementTypeChecker());
			s_NormalCheckers.set_Item(EElementNormalFixedConditionType.CheckTargetElementId, (IConditionChecker)new CheckTargetElementIdChecker());
			s_NormalCheckers.set_Item(EElementNormalFixedConditionType.CheckSelfElementId, (IConditionChecker)new CheckSelfElementIdChecker());
			s_NormalCheckers.set_Item(EElementNormalFixedConditionType.SelfEntityId, (IConditionChecker)new SelfEntityIdChecker());
			s_NormalCheckers.set_Item(EElementNormalFixedConditionType.TargetEntityId, (IConditionChecker)new TargetEntityIdChecker());
			s_NormalCheckers.set_Item(EElementNormalFixedConditionType.TargetEntityType, (IConditionChecker)new TargetEntityTypeChecker());
			s_NormalCheckers.set_Item(EElementNormalFixedConditionType.SelfEntityType, (IConditionChecker)new SelfEntityTypeChecker());
			s_NormalCheckers.set_Item(EElementNormalFixedConditionType.SelfStayType, (IConditionChecker)new SelfStayTypeChecker());
			s_NormalCheckers.set_Item(EElementNormalFixedConditionType.CheckSelfMonsterType, (IConditionChecker)new CheckSelfMonsterTypeChecker());
			s_NormalCheckers.set_Item(EElementNormalFixedConditionType.CheckSelfElementalType, (IConditionChecker)new CheckSelfElementalTypeChecker());
			s_NormalCheckers.set_Item(EElementNormalFixedConditionType.CheckMountMoveType, (IConditionChecker)new CheckMountMoveTypeChecker());
			s_NormalCheckers.set_Item(EElementNormalFixedConditionType.CheckFsmState, (IConditionChecker)new CheckFsmStateChecker());
			s_NormalCheckers.set_Item(EElementNormalFixedConditionType.CheckFsmStateNot, (IConditionChecker)new CheckFsmStateNotChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckSkillSlot, (IConditionChecker)new CheckSkillSlotChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckSkillType, (IConditionChecker)new CheckSkillTypeChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckSkillId, (IConditionChecker)new CheckSkillIdChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.HasElementId, (IConditionChecker)new TriggerHasElementIdChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.HasElementType, (IConditionChecker)new TriggerHasElementTypeChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckElementType, (IConditionChecker)new CheckElementTypeChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckDamageType, (IConditionChecker)new CheckDamageTypeChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckTargetElementId, (IConditionChecker)new TriggerCheckTargetElementIdChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckSelfElementId, (IConditionChecker)new TriggerCheckSelfElementIdChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckElementId, (IConditionChecker)new CheckElementIdChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.SelfEntityId, (IConditionChecker)new TriggerSelfEntityIdChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.TargetEntityId, (IConditionChecker)new TriggerTargetEntityIdChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.TargetEntityType, (IConditionChecker)new TriggerTargetEntityTypeChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.SelfEntityType, (IConditionChecker)new TriggerSelfEntityTypeChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckSelfStayType, (IConditionChecker)new TriggerCheckSelfStayTypeChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckTargetStayType, (IConditionChecker)new CheckTargetStayTypeChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckSelfHeroPosition, (IConditionChecker)new CheckSelfHeroPositionChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckTargetHeroPosition, (IConditionChecker)new CheckTargetHeroPositionChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.HpChangeIndex, (IConditionChecker)new HpChangeIndexChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckFsmState, (IConditionChecker)new CheckFsmStateChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckFsmStateNot, (IConditionChecker)new CheckFsmStateNotChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckTargetMonsterType, (IConditionChecker)new CheckTargetMonsterTypeChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckSelfMonsterType, (IConditionChecker)new TriggerCheckSelfMonsterTypeChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckTargetElementalType, (IConditionChecker)new CheckTargetElementalTypeChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckSelfElementalType, (IConditionChecker)new TriggerCheckSelfElementalTypeChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckMountMoveTypeEnter, (IConditionChecker)new CheckMountMoveTypeEnterChecker());
			s_TriggerCheckers.set_Item(EElementTriggerFixedConditionType.CheckMountMoveTypeExit, (IConditionChecker)new CheckMountMoveTypeExitChecker());
			s_Initialized = true;
		}
	}

	public static void Warmup()
	{
		Initialize();
		ConditionEvaluator.Evaluate(TTriggerElementParams.TriggerConditionType.Trigger, EElementTriggerConditionType.AND, default, null, null, null, null, null);
	}

	public static bool CheckNormalCondition(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		Initialize();
		EElementNormalFixedConditionType conditionParam = (EElementNormalFixedConditionType)condition.conditionParam1;
		if (s_NormalCheckers.TryGetValue(conditionParam, out var value))
		{
			return value.Check(condition, triggerData, triggerTargetList);
		}
		return false;
	}

	public static bool CheckTriggerCondition(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData, List<EntityHandle> triggerTargetList)
	{
		Initialize();
		EElementTriggerFixedConditionType conditionParam = (EElementTriggerFixedConditionType)condition.conditionParam1;
		if (s_TriggerCheckers.TryGetValue(conditionParam, out var value))
		{
			return value.Check(condition, triggerData, triggerTargetList);
		}
		return false;
	}
}
