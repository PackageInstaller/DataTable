using System.Collections.Generic;

public class Skill40222 : PassiveSkillCtrl
{
	private int _targetSkillId = 10155;

	private int _chargeSelfProbability = 50;

	private int _chargeSelfPower = 2;

	private int _chargeFriendsPower = 2;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_targetSkillId = int.Parse(skill.skBase.SkillParameter[0]);
		_chargeSelfProbability = int.Parse(skill.skBase.SkillParameter[1]);
		_chargeSelfPower = int.Parse(skill.skBase.SkillParameter[2]);
		_chargeFriendsPower = int.Parse(skill.skBase.SkillParameter[3]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _dynamicId || battleUnitActEndAddBuff.Type != PerformProcessType.Skill || !(battleUnitActEndAddBuff.CheckParm is SkillCheckParam skillCheckParam) || skillCheckParam.Attacker.model.dynamicId != _dynamicId || skillCheckParam.SkillInfo.ID != _targetSkillId)
		{
			return;
		}
		RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		if (_chargeSelfProbability < 100)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(battleUnitActEndAddBuff.PerformData);
			if (probabilityTriggerData.GetIsTriggerByProbability(_chargeSelfProbability))
			{
				ChargePowerData.RawChargePower(battleUnitActEndAddBuff.PerformData, _unit, _targetSkillId, _chargeSelfPower);
			}
		}
		else
		{
			ChargePowerData.RawChargePower(battleUnitActEndAddBuff.PerformData, _unit, _targetSkillId, _chargeSelfPower);
		}
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos);
		foreach (BaseUnitCtrl item in skillTargets)
		{
			ActiveSkillCtrl chargeSkill = item.skillCtrl.GetChargeSkill();
			if (chargeSkill != null)
			{
				ChargePowerData.RawChargePower(battleUnitActEndAddBuff.PerformData, item, chargeSkill.SkillInfo.ID, _chargeFriendsPower);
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
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
