using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_SelfCustomProperty : SkillTrigger
{
	private ECustomProperty propertyType;

	private int value;

	protected override ESkillTriggerType triggerType => ESkillTriggerType.SelfCustomProperty;

	protected override void OnInitialize(Skill skill, TriggerConfig config)
	{
		base.OnInitialize(skill, config);
		if (config.customConfig is SkillTrigger_SelfCustomProperty_ConfigData skillTrigger_SelfCustomProperty_ConfigData)
		{
			propertyType = (ECustomProperty)skillTrigger_SelfCustomProperty_ConfigData.propertyType;
			value = skillTrigger_SelfCustomProperty_ConfigData.value;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<ECustomProperty, string, Unit>(EBattleTriggerType.Battle_SetCustomProperty, OnEvent);
	}

	private void OnEvent(ECustomProperty rType, string key, Unit rTarget)
	{
		if (propertyType == rType && rTarget.guid == executor.guid)
		{
			CustomPropertyComponent component = rTarget.GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent);
			if (component == null || value <= 0 || component.GetProperty<int>(rType) >= value)
			{
				SelectParam selectParam = ClassPool.Get<SelectParam>();
				selectParam.unit = skill.executor;
				selectParam.pos = selectParam.unit.pos;
				OnTrigger(selectParam);
				ClassPool.Put(selectParam);
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		propertyType = ECustomProperty.Min;
		value = 0;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
