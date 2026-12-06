using System.Collections.Generic;
using UnityEngine;

public class Skill40224 : PassiveSkillCtrl
{
	private int _repairArmorPercent;

	private int _cd;

	private SkillCounter _cdCounter;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_repairArmorPercent = int.Parse(skill.skBase.SkillParameter[0]);
		_cd = int.Parse(_skill.skBase.SkillParameter[1]);
		_cdCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_unit.MoveIgnoreMobilityCost(ignore: true);
		_skillEventListener.RawAddListener(performData, 0);
		_skillEventListener.RawAddListener(performData, 85);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	private void OnBattleRound(int id, IParam param)
	{
		if (_cdCounter.GetCounterTimes() > 0)
		{
			BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
			_cdCounter.RawChangeCount(battleRoundEvtParam.PerformData, isSet: false, -1);
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		if (_cdCounter.GetCounterTimes() > 0)
		{
			return;
		}
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _unit.model.dynamicId || (battleUnitActEndAddBuff.Type != PerformProcessType.Attack && battleUnitActEndAddBuff.Type != PerformProcessType.Skill))
		{
			return;
		}
		if (battleUnitActEndAddBuff.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.skBase.SkillType != SkillType.Attack)
			{
				return;
			}
		}
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos);
		if (skillTargets.Count <= 1)
		{
			int value = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _repairArmorPercent) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, value, onlyArmor: true);
			EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
			enterExtraActionParam.Attacker = _unit;
			if (battleUnitActEndAddBuff.PerformData.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam))
			{
				_cdCounter.RawChangeCount(battleUnitActEndAddBuff.PerformData, isSet: true, _cd);
			}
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
		_skillEventListener.RawRemoveListener(performData, 0);
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_cdCounter.Clear();
	}
}
