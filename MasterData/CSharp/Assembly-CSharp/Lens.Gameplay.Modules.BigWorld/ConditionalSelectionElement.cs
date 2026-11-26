using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class ConditionalSelectionElement : BaseElement
{
	private AliveData m_data;

	private ConfigTConditionalSelectionElementParams m_params;

	private int m_randomMaxNum;

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		float num = BattleConfigManager.elementFormulaConfig.GetId(m_params.baseIntParams[0]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		if ((float)BuffService.RandomRange(this, 0, 10000) > num * 10000f)
		{
			free = true;
			return false;
		}
		return true;
	}

	public override void Execute()
	{
		m_data = p_executeData;
		base.Execute();
		ExecuteCondition();
	}

	private void ExecuteCondition()
	{
		using ElementTriggerDataBase elementTriggerDataBase = SkillUtility.GetElementTriggerData<ElementTriggerDataBase>(p_attacker, p_executor, p_executor);
		elementTriggerDataBase.elementParams = config;
		int randomNum = BuffService.RandomRange(this, 0, m_randomMaxNum);
		int num = 0;
		foreach (ConfigConditionalSelectionData triggerData in m_params.triggerDataList)
		{
			bool flag = false;
			if (m_params.conditionalSelectionType == TConditionalSelectionElementParams.EConditionalSelectionType.Conditional)
			{
				flag = CheckCondition(elementTriggerDataBase, triggerData.triggerConditionList, triggerData.conditionType);
			}
			else
			{
				int num2 = num + triggerData.selectionParam1 * 10000;
				flag = CheckProbability(randomNum, num, num2);
				num = num2;
			}
			if (flag)
			{
				Trigger(triggerData.triggerEffectList, elementTriggerDataBase);
				break;
			}
		}
	}

	private bool CheckProbability(int randomNum, int tmpLastMaxNum, int tmpMaxNum)
	{
		if (randomNum >= tmpLastMaxNum && randomNum < tmpMaxNum)
		{
			return true;
		}
		return false;
	}

	private void Trigger(ConfigArray<ConfigConditionalSelectionEffect> effectList, ElementTriggerDataBase triggerData)
	{
		for (int i = 0; i < effectList.Count; i++)
		{
			TriggerEffect(effectList[i], p_executor);
		}
	}

	private void TriggerEffect(ConfigConditionalSelectionEffect effect, EntityHandle target)
	{
		if (target != null && IsEqualCast(target))
		{
			ConfigObject targetElement = effect.targetElement;
			if (!(targetElement == null) && p_source != null && p_source.IsValid())
			{
				IElement element = ParseChild(effect.targetElementUID);
				element.SetExecutor(p_executor, target, p_source);
				element?.Parse(targetElement, new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
				element.isFromStackElement = isFromStackElement;
				target.entity.Execute(element);
			}
		}
	}

	private bool CheckCondition(ElementTriggerDataBase triggerData, ConfigArray<ConfigTriggerElementCondition> list, EElementTriggerConditionType triggerConditionType)
	{
		for (int i = 0; i < list.Count; i++)
		{
			ConfigTriggerElementCondition condition = list[i];
			bool flag = false;
			if (condition.conditionParam1 >= 5000)
			{
				if (BattleConfigManager.elementFormulaConfig.GetId(condition.conditionParam2).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData) > 0f)
				{
					flag = true;
				}
			}
			else
			{
				flag = CheckNormalCondition(condition, triggerData);
			}
			if (triggerConditionType == EElementTriggerConditionType.AND && !flag)
			{
				return false;
			}
			if ((triggerConditionType == EElementTriggerConditionType.OR) & flag)
			{
				return true;
			}
			if (triggerConditionType == EElementTriggerConditionType.ORNOT && !flag)
			{
				return true;
			}
			if ((triggerConditionType == EElementTriggerConditionType.ANDNOT) & flag)
			{
				return false;
			}
		}
		if (triggerConditionType != EElementTriggerConditionType.AND)
		{
			return triggerConditionType == EElementTriggerConditionType.ANDNOT;
		}
		return true;
	}

	private bool CheckNormalCondition(ConfigTriggerElementCondition condition, ElementTriggerDataBase triggerData)
	{
		bool result = false;
		switch ((EElementNormalFixedConditionType)condition.conditionParam1)
		{
		case EElementNormalFixedConditionType.CheckTargetElementId:
		{
			List<BaseElement> list = triggerData.target.GetEntity<AliveEntity>()?.data.elementProperty.existElements;
			if (list == null)
			{
				break;
			}
			for (int j = 0; j < list.Count; j++)
			{
				if (list.get_Item(j).elementId == condition.conditionParam2)
				{
					result = true;
					break;
				}
			}
			break;
		}
		case EElementNormalFixedConditionType.HasElementId:
		case EElementNormalFixedConditionType.CheckSelfElementId:
		{
			List<BaseElement> existElements = triggerData.self.GetEntity<AliveEntity>().data.elementProperty.existElements;
			for (int i = 0; i < existElements.Count; i++)
			{
				if (existElements.get_Item(i).elementId == condition.conditionParam2)
				{
					result = true;
					break;
				}
			}
			break;
		}
		case EElementNormalFixedConditionType.SelfEntityId:
			result = triggerData.self.GetEntity<AliveEntity>().data.entityId == condition.conditionParam2;
			break;
		case EElementNormalFixedConditionType.TargetEntityId:
			result = triggerData.target.GetEntity<AliveEntity>().data.entityId == condition.conditionParam2;
			break;
		case EElementNormalFixedConditionType.TargetEntityType:
			result = triggerData.target.GetEntity<AliveEntity>().data.entityType == (EEntityType)condition.conditionParam2;
			break;
		case EElementNormalFixedConditionType.SelfEntityType:
			result = triggerData.self.GetEntity<AliveEntity>().data.entityType == (EEntityType)condition.conditionParam2;
			break;
		case EElementNormalFixedConditionType.CheckSelfMonsterType:
			if (triggerData.self != null && triggerData.self.GetEntity<AliveEntity>() is MonsterEntity monsterEntity)
			{
				int conditionParam2 = condition.conditionParam2;
				int num = 1 << (int)monsterEntity.data.monsterType;
				result = (conditionParam2 & num) != 0;
			}
			break;
		case EElementNormalFixedConditionType.CheckSelfElementalType:
			if (triggerData.self != null)
			{
				AliveEntity entity = triggerData.self.GetEntity<AliveEntity>();
				if (entity != null)
				{
					int conditionParam = condition.conditionParam2;
					result = (entity.data.elementProperty.entityElementType & conditionParam) != 0;
				}
			}
			break;
		case EElementNormalFixedConditionType.CheckMountMoveType:
			if (triggerData.self != null && triggerData.self.GetEntity<AliveEntity>() is MountEntity { data: var data } && data.entityType == EEntityType.Mount && data.isMainControl)
			{
				result = data.controlProperty.currentMoveType == (ControlProperty.EMoveType)condition.conditionParam2;
			}
			break;
		}
		return result;
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		ParseBase(m_params = param.ReadAs<ConfigTConditionalSelectionElementParams>(), source, verifyInfo);
		isLasting = true;
		m_randomMaxNum = 0;
		foreach (ConfigConditionalSelectionData triggerData in m_params.triggerDataList)
		{
			m_randomMaxNum += triggerData.selectionParam1;
		}
		m_randomMaxNum *= 10000;
	}

	protected override void OnInitTotalTime()
	{
		totalTime = CheckIsForever(m_params.lastTime);
	}

	public override void DecreaseLayer(int count)
	{
		base.DecreaseLayer(count);
		_ = p_executed;
	}

	public override void Combine(IElement element)
	{
		base.Combine(element);
		if (element.endTime > endTime)
		{
			totalTime = duration + element.totalTime;
		}
		int num = element.numberLayers;
		int num2 = numberLayers;
		numberLayers += num;
		numberLayers = MyMath.Min(combineNumber, numberLayers);
		if (numberLayers != num2)
		{
			ExecuteCondition();
		}
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		ConditionalSelectionElement conditionalSelectionElement = element as ConditionalSelectionElement;
		m_params = conditionalSelectionElement.m_params;
		m_randomMaxNum = conditionalSelectionElement.m_randomMaxNum;
		totalTime = conditionalSelectionElement.totalTime;
	}

	private bool IsEqualCast(EntityHandle target)
	{
		if (target.entity is MonsterEntity monsterEntity)
		{
			if (BattleManager.IsInBattle(target))
			{
				return monsterEntity.GetMonsterScene() == EEntityScene.Battle;
			}
			return true;
		}
		return true;
	}

	protected override void OnReset_Internal()
	{
		totalTime = 0f;
		m_params = default;
	}
}
