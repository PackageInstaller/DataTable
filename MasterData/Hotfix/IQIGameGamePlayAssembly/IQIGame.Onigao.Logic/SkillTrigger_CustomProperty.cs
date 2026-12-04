using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_CustomProperty : SkillTrigger
{
	private ECustomProperty propertyType;

	private int value;

	private string customKey;

	private bool onlySelf;

	protected override ESkillTriggerType triggerType => ESkillTriggerType.CustomProperty;

	protected override void OnInitialize(Skill skill, TriggerConfig config)
	{
		base.OnInitialize(skill, config);
		if (config.customConfig is SkillTrigger_CustomProperty_ConfigData skillTrigger_CustomProperty_ConfigData)
		{
			propertyType = (ECustomProperty)skillTrigger_CustomProperty_ConfigData.propertyType;
			value = skillTrigger_CustomProperty_ConfigData.value;
			customKey = skillTrigger_CustomProperty_ConfigData.customKey;
			onlySelf = skillTrigger_CustomProperty_ConfigData.onlySelf;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<ECustomProperty, string, Unit>(EBattleTriggerType.Battle_SetCustomProperty, OnEvent);
	}

	private void OnEvent(ECustomProperty rType, string customKey, Unit rTarget)
	{
		if (onlySelf && rTarget.guid != executor.guid)
		{
			return;
		}
		CustomPropertyComponent component = rTarget.GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent);
		if (component == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(this.customKey))
		{
			if (propertyType != rType || (value > 0 && component.GetProperty<int>(rType) < value))
			{
				return;
			}
		}
		else if (this.customKey != customKey || (value > 0 && component.GetProperty(this.customKey) < value))
		{
			return;
		}
		SelectParam selectParam = ClassPool.Get<SelectParam>();
		selectParam.unit = skill.executor;
		selectParam.pos = selectParam.unit.pos;
		OnTrigger(selectParam);
		ClassPool.Put(selectParam);
	}

	public override void OnReset()
	{
		base.OnReset();
		propertyType = ECustomProperty.Min;
		value = 0;
		customKey = null;
		onlySelf = false;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
