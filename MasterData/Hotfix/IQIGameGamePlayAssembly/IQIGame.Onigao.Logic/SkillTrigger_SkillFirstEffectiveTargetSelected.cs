using System.Collections.Generic;
using System.Linq;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_SkillFirstEffectiveTargetSelected : SkillTrigger
{
	private ESkillType _skillType;

	private ETargetRelation _relation;

	private bool _trigger;

	private int _buffTag;

	private int _skillTag;

	private EDamageType _skillElementType;

	private ETargetRelation _targetRelation;

	private int _targetBuffTag;

	protected override ESkillTriggerType triggerType => ESkillTriggerType.SkillFirstEffectiveTargetSelected;

	protected override void OnInitialize(Skill skill, TriggerConfig config)
	{
		base.OnInitialize(skill, config);
		if (config.customConfig is SkillTrigger_SkillFirstEffectiveTargetSelected_ConfigData skillTrigger_SkillFirstEffectiveTargetSelected_ConfigData)
		{
			_skillType = (ESkillType)skillTrigger_SkillFirstEffectiveTargetSelected_ConfigData.skillType;
			_relation = (ETargetRelation)skillTrigger_SkillFirstEffectiveTargetSelected_ConfigData.relation;
			_trigger = skillTrigger_SkillFirstEffectiveTargetSelected_ConfigData.trigger;
			_buffTag = skillTrigger_SkillFirstEffectiveTargetSelected_ConfigData.buffTag;
			_skillTag = skillTrigger_SkillFirstEffectiveTargetSelected_ConfigData.skillTag;
			_skillElementType = skillTrigger_SkillFirstEffectiveTargetSelected_ConfigData.elementType;
			_targetRelation = (ETargetRelation)skillTrigger_SkillFirstEffectiveTargetSelected_ConfigData.targetRelation;
			_targetBuffTag = skillTrigger_SkillFirstEffectiveTargetSelected_ConfigData.targetBuffTag;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<SkillPart, SelectParam, IReadOnlyList<IUnit>, bool>(EBattleTriggerType.Battle_SkillFirstEffectiveTargetSelected, OnFirstEffectiveTargetSelected);
	}

	private void OnFirstEffectiveTargetSelected(SkillPart skillPart, SelectParam input, IReadOnlyList<IUnit> firstEffectiveTargets, bool bTrigger)
	{
		Skill skill = skillPart.skill;
		if ((!_trigger & bTrigger) || (_skillType != ESkillType.None && (_skillType & skill.skillType) == 0) || (_relation != ETargetRelation.None && (_relation & BattleUtil.CheckRelation(executor, skill.executor)) == 0) || (_buffTag > 0 && !skill.executor.GetComponent<BuffComponent>(ETComponentType.BuffComponent).ContainsTag(_buffTag)) || (_skillTag > 0 && !skill.config.SkillTag.Contains(_skillTag)) || (_skillElementType != EDamageType.None && ((uint)_skillElementType & (uint)(1 << skill.config.ElementType)) == 0))
		{
			return;
		}
		Skill skill2 = base.skill;
		for (int i = 0; i < firstEffectiveTargets.Count; i++)
		{
			if (base.skill != skill2)
			{
				break;
			}
			if (!CheckTrigger())
			{
				break;
			}
			if (firstEffectiveTargets.get_Item(i) is Unit unit && (_targetRelation == ETargetRelation.None || (_targetRelation & BattleUtil.CheckRelation(executor, unit)) != 0) && (_targetBuffTag <= 0 || unit.GetComponent<BuffComponent>(ETComponentType.BuffComponent).ContainsTag(_targetBuffTag)))
			{
				SelectParam selectParam = ClassPool.Get<SelectParam>();
				try
				{
					selectParam.unit = unit;
					selectParam.pos = unit.pos;
					selectParam.aspect = input.aspect;
					OnTrigger(selectParam, skillPart);
				}
				finally
				{
					ClassPool.Put(selectParam);
				}
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		_skillType = ESkillType.None;
		_relation = ETargetRelation.None;
		_trigger = false;
		_buffTag = 0;
		_skillTag = 0;
		_skillElementType = EDamageType.None;
		_targetRelation = ETargetRelation.None;
		_targetBuffTag = 0;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
