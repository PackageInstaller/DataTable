using System.Collections.Generic;

public class Skill40235 : PassiveSkillCtrl
{
	private int _needTargetFriendsCount = 4;

	private int _targetSkillId = 10165;

	private int _chargePower = 2;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_needTargetFriendsCount = int.Parse(skill.skBase.SkillParameter[0]);
		_targetSkillId = int.Parse(skill.skBase.SkillParameter[1]);
		_chargePower = int.Parse(skill.skBase.SkillParameter[2]);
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
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _unit.model.dynamicId || battleUnitActEndAddBuff.Type != PerformProcessType.Skill)
		{
			return;
		}
		SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
		if (skillCheckParam.SkillInfo.ID != _targetSkillId)
		{
			return;
		}
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos);
		if (skillTargets.Count < _needTargetFriendsCount)
		{
			return;
		}
		EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
		enterExtraActionParam.Attacker = _unit;
		battleUnitActEndAddBuff.PerformData.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
		foreach (BaseUnitCtrl item in skillTargets)
		{
			ActiveSkillCtrl chargeSkill = item.skillCtrl.GetChargeSkill();
			if (chargeSkill != null)
			{
				ChargePowerData.RawChargePower(battleUnitActEndAddBuff.PerformData, item, chargeSkill.SkillInfo.ID, _chargePower);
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
