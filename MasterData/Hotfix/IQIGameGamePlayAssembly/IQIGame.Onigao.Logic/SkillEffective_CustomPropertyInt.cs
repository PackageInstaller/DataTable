using System;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_CustomPropertyInt : SkillEffective
{
	public enum ECustomPropertyChangeType
	{
		Add,
		Remove,
		Set,
		Reset
	}

	protected override ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		startResp = null;
		if (data.effectiveConfig.customConfig is SkillEffective_CustomProperty_ConfigData skillEffective_CustomProperty_ConfigData)
		{
			int valueToInt = skillEffective_CustomProperty_ConfigData.value.GetValueToInt(context.skill.executor, target, LFloat.zero);
			Unit rTarget = (skillEffective_CustomProperty_ConfigData.activeToExecuter ? context.skill.executor : target);
			SetProperty(rTarget, (ECustomProperty)skillEffective_CustomProperty_ConfigData.propertyKey, skillEffective_CustomProperty_ConfigData.customKey, (ECustomPropertyChangeType)skillEffective_CustomProperty_ConfigData.type, valueToInt);
		}
		return null;
	}

	protected override ISerializeCustomPOD OnActionExecute(SkillEffectiveData data, SkillActionNode action, Unit target, ref SkillEffectiveContext context, int effectiveIndex)
	{
		if (action.customConfig is SkillEffectiveAction_CustomProperty_ConfigData { value: var value } skillEffectiveAction_CustomProperty_ConfigData)
		{
			int value2 = value?.GetValue(context.skill.executor, target, context).ToInt() ?? 0;
			Unit rTarget = (skillEffectiveAction_CustomProperty_ConfigData.activeToExecutor ? context.skill.executor : target);
			SetProperty(rTarget, (ECustomProperty)skillEffectiveAction_CustomProperty_ConfigData.propertyKey, skillEffectiveAction_CustomProperty_ConfigData.customKey, (ECustomPropertyChangeType)skillEffectiveAction_CustomProperty_ConfigData.type, value2);
		}
		return null;
	}

	private void SetProperty(Unit rTarget, ECustomProperty property, string customKey, ECustomPropertyChangeType changeType, int value)
	{
		CustomPropertyComponent component = rTarget.GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent);
		if (component != null)
		{
			int val = 0;
			switch (changeType)
			{
			case ECustomPropertyChangeType.Add:
				val = (string.IsNullOrEmpty(customKey) ? component.GetProperty<int>(property) : component.GetProperty(customKey)) + value;
				break;
			case ECustomPropertyChangeType.Remove:
				val = (string.IsNullOrEmpty(customKey) ? component.GetProperty<int>(property) : component.GetProperty(customKey)) - value;
				break;
			case ECustomPropertyChangeType.Set:
				val = value;
				break;
			}
			val = Math.Max(val, 0);
			if (string.IsNullOrEmpty(customKey))
			{
				component.SetProperty(property, val, ETAnyType.Int32);
			}
			else
			{
				component.SetProperty(customKey, val);
			}
		}
	}
}
