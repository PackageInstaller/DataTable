using System.Collections.Generic;

public class Skill45273 : PassiveSkillCtrl, IPassiveSkillCD
{
	private SkillEventListener _skillEventListener;

	private SkillCDCtrl _skillCDCtrl;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillCDCtrl = new SkillCDCtrl();
		_skillCDCtrl.Init(_dynamicId, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		if (_skillCDCtrl.CooldownRound > 0)
		{
			return;
		}
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Type == PerformProcessType.AttackBack || battleUnitActEndAddBuff.Type == PerformProcessType.SkillBack || battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _unit.model.dynamicId)
		{
			return;
		}
		RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, battleUnitActEndAddBuff.ProcessAttacker, _skill.skBase.BuffData.get_Item(0));
		List<BaseUnitCtrl> surroundingUnits = FindTargetHelper.GetSurroundingUnits(_unit, 2);
		for (int i = 0; i < surroundingUnits.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = surroundingUnits.get_Item(i);
			if (baseUnitCtrl.model.ArmySpecify == ArmySpecify.Light && !_unit.model.IsEnemyForce(baseUnitCtrl.model))
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, baseUnitCtrl, _skill.skBase.BuffData.get_Item(0));
			}
		}
		RawTriggerCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		_skillCDCtrl.AfterSkillTrigger();
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		_skillCDCtrl.SetSkillReady();
	}

	public SkillCDCtrl GetCDCtrl()
	{
		return _skillCDCtrl;
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_skillCDCtrl.Clear();
		_skillEventListener.Clear();
	}
}
