using System.Collections.Generic;

public class Skill40102Buff : PassiveSkillCtrl
{
	private int _weaponForcePercent;

	private int _count;

	private int _addDamagePercent;

	private List<int> _buffId = new List<int> { 216, 217, 218, 348, 349 };

	private SkillCounter _curCounter;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_weaponForcePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_count = int.Parse(_skill.skBase.SkillParameter[1]);
		_curCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_curCounter.SetTimes(_count);
		_addDamagePercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(94, OnBeforeActedTriggerAttack, this);
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 94);
		_skillEventListener.RawAddListener(performData, 0);
		_skillEventListener.RawAddListener(performData, 43);
	}

	private void OnBeforeActedTriggerAttack(int id, IParam param)
	{
		ActedTriggerAttackCheckParam actedTriggerAttackCheckParam = param as ActedTriggerAttackCheckParam;
		if (_curCounter.GetCounterTimes() > 0 && actedTriggerAttackCheckParam.Type == PerformProcessType.Attack && actedTriggerAttackCheckParam.ProcessAttacker.model.ArmyTypes.Contains(ArmyType.Air))
		{
			List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos);
			if (skillTargets.Contains(actedTriggerAttackCheckParam.Targets.get_Item(0)))
			{
				RawImgTipCommand.CreateAndExcute(actedTriggerAttackCheckParam.PerformData, _unit, ImgTipType.Xiangong);
				actedTriggerAttackCheckParam.PerformData.TryAddPreviewUnit(_unit);
				RawAttackCommand.CreateAndExcute(actedTriggerAttackCheckParam.PerformData, _unit, actedTriggerAttackCheckParam.ProcessAttacker, _weaponForcePercent, DamageType.AttackBackDamage, string.Empty, needCheckTargetDead: true);
				_curCounter.RawChangeCount(actedTriggerAttackCheckParam.PerformData, isSet: false, -1);
			}
		}
	}

	private void OnBattleRound(int id, IParam param)
	{
		_curCounter.SetTimes(_count);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId != _unit.model.dynamicId || (beforeDamageParam.Type != DamageType.AttackDamage && beforeDamageParam.Type != DamageType.AttackBackDamage && beforeDamageParam.Type != DamageType.SkillDamage))
		{
			return;
		}
		PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
		if (_unit.model.ActiveSkill.Count > 1)
		{
			int id2 = _buffId.get_Item(_unit.model.ActiveSkill.get_Item(1).Lv);
			if (_unit.BuffContainer.CheckHadBuff(id2))
			{
				previewUnit.IgnoreDefense = true;
				previewUnit.IsTraverse = false;
			}
		}
		if (beforeDamageParam.Target.model.ArmySoldier == ArmySoldier.AirFighter && beforeDamageParam.Target.model.ArmySpecify == ArmySpecify.Heavy)
		{
			previewUnit.DamageChangePercent += _addDamagePercent;
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 94);
		_skillEventListener.RawRemoveListener(performData, 0);
		_skillEventListener.RawRemoveListener(performData, 43);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_curCounter.Clear();
	}
}
