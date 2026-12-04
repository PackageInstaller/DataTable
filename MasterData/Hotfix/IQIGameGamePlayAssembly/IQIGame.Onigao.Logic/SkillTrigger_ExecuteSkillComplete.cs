using System.Linq;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_ExecuteSkillComplete : SkillTrigger
{
	private ESkillType _skillType;

	private ETargetRelation _relation;

	private bool _trigger;

	private bool _inputExecutor;

	private int _buffTag;

	private int _skillTag;

	private EDamageType _skillElementType;

	protected override ESkillTriggerType triggerType => ESkillTriggerType.ExecuteSkillComplete;

	protected override void OnInitialize(Skill skill, TriggerConfig config)
	{
		base.OnInitialize(skill, config);
		if (config.customConfig is SkillTrigger_ExecuteSkillComplete_ConfigData skillTrigger_ExecuteSkillComplete_ConfigData)
		{
			_skillType = (ESkillType)skillTrigger_ExecuteSkillComplete_ConfigData.skillType;
			_relation = (ETargetRelation)skillTrigger_ExecuteSkillComplete_ConfigData.relation;
			_trigger = skillTrigger_ExecuteSkillComplete_ConfigData.trigger;
			_inputExecutor = skillTrigger_ExecuteSkillComplete_ConfigData.inputExecutor;
			_buffTag = skillTrigger_ExecuteSkillComplete_ConfigData.buffTag;
			_skillTag = skillTrigger_ExecuteSkillComplete_ConfigData.skillTag;
			_skillElementType = skillTrigger_ExecuteSkillComplete_ConfigData.elementType;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		AddListener<SkillPart, SelectParam, object, bool>(EBattleTriggerType.Battle_ExecuteSkillComplete, OnEvent);
	}

	private void OnEvent(SkillPart skillPart, SelectParam input, object param, bool bTrigger)
	{
		Skill skill = skillPart.skill;
		if (!(!_trigger & bTrigger) && (_skillType == ESkillType.None || (_skillType & skill.skillType) != 0) && (_relation == ETargetRelation.None || (_relation & BattleUtil.CheckRelation(executor, skill.executor)) != 0) && (_buffTag <= 0 || skill.executor.GetComponent<BuffComponent>(ETComponentType.BuffComponent).ContainsTag(_buffTag)) && (_skillTag <= 0 || skill.config.SkillTag.Contains(_skillTag)) && (_skillElementType == EDamageType.None || ((uint)_skillElementType & (uint)(1 << skill.config.ElementType)) != 0))
		{
			SelectParam selectParam = ClassPool.Get<SelectParam>();
			if (_inputExecutor)
			{
				selectParam.unit = base.skill.executor;
				selectParam.pos = selectParam.unit.pos;
			}
			else
			{
				selectParam.unit = input.unit;
				selectParam.pos = input.pos;
				selectParam.aspect = input.aspect;
			}
			OnTrigger(selectParam, skillPart);
			ClassPool.Put(selectParam);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		_skillType = ESkillType.None;
		_relation = ETargetRelation.None;
		_trigger = false;
		_inputExecutor = false;
		_buffTag = 0;
		_skillTag = 0;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
