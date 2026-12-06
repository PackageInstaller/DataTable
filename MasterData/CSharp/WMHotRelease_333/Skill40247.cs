using System.Collections.Generic;
using UnityEngine;

public class Skill40247 : PassiveSkillCtrl
{
	private int _subPercentOfHp = 15;

	private int _perHitChargePower = 1;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_subPercentOfHp = int.Parse(_skill.skBase.SkillParameter[0]);
		_perHitChargePower = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(15, OnUnitActEnd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 15);
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if ((battleUnitActEndEvtParam.Type != PerformProcessType.Idle && battleUnitActEndEvtParam.Type != PerformProcessType.Move) || battleUnitActEndEvtParam.dynamicId != _unit.model.dynamicId)
		{
			return;
		}
		_unit.view.SetDefaultIndicatorDir();
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos);
		if (skillTargets.Count == 0)
		{
			RawOnlyPerformCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, _skill.skBase.skillPerform, needInterceptPerform: false);
			return;
		}
		RawPlayTimeLineCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, skillTargets.get_Item(0), _skill.skBase.skillPerform, DamageType.SkillDamage);
		battleUnitActEndEvtParam.PerformData.TryAddPreviewUnit(_unit);
		DamageType damageType = DamageType.SkillDamage;
		for (int i = 0; i < skillTargets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = skillTargets.get_Item(i);
			battleUnitActEndEvtParam.PerformData.TryAddPreviewUnit(baseUnitCtrl);
			DamagePerformData battleData = BattleDataPool.Inst.GetBattleData<DamagePerformData>();
			battleData.DataType = PerformDataType.Damage;
			battleData.damageType = damageType;
			battleData.TimelineEvent = ((i != 0) ? string.Empty : "damage");
			battleData.AttackerId = _unit.model.dynamicId;
			battleData.Target = baseUnitCtrl;
			int a = Mathf.FloorToInt((float)((int)baseUnitCtrl.model.Hp * _subPercentOfHp) * 0.01f);
			a = Mathf.Max(a, 1);
			battleData.SetDamage(battleUnitActEndEvtParam.PerformData, a, onlyHp: false, onlyArmor: false);
			battleData.damageShowType = DamageValueAnimType.DotNum;
			battleUnitActEndEvtParam.PerformData.AppendPerform(battleData);
			battleData.PreExcute();
			DamageHelper.DispatchBattleEventOfFixedDamage(battleUnitActEndEvtParam.PerformData, _unit, _unit.model.unitForce, baseUnitCtrl, a, baseUnitCtrl.model.pos);
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, baseUnitCtrl, _skill.skBase.BuffData.get_Item(0));
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, baseUnitCtrl, _skill.skBase.BuffData.get_Item(1));
		}
		foreach (BaseUnitCtrl item in skillTargets)
		{
			if ((int)item.model.Hp <= 0)
			{
				RawUnitDeadCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, item, _unit.model.dynamicId, damageType, forceDead: false);
			}
		}
		RawTimeLineFinishCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit.model.dynamicId, needWaitFinish: true);
		if (_unit.model.ActiveSkill.Count == 2 && _unit.model.ActiveSkill.get_Item(1).skBase.CDType != SkillCDType.CD)
		{
			ChargePowerData.RawChargePower(battleUnitActEndEvtParam.PerformData, _unit, _unit.model.ActiveSkill.get_Item(1).ID, skillTargets.Count * _perHitChargePower);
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
		_skillEventListener.RawRemoveListener(performData, 15);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
