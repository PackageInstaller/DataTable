using UnityEngine;

public class Skill40107Buff : PassiveSkillCtrl
{
	private int _statusID;

	private int _moveValue;

	private int _motorAddPercent;

	private int _changeValue;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusID = int.Parse(_skill.skBase.SkillParameter[0]);
		_moveValue = int.Parse(_skill.skBase.SkillParameter[1]);
		_motorAddPercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_changeValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.MotorValue) * _motorAddPercent) * 0.01f);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
		_skillEventListener.AddEventInfo(4, OnUnitDead, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
		_skillEventListener.RawAddListener(performData, 4);
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.casterDynamicId == _unit.model.dynamicId && _unit.model.CommandSkill != null)
		{
			int iD = _unit.model.CommandSkill.ID;
			SkillCDCtrl skillCDCtrl = _unit.skillCtrl.GetActiveSkill(iD).CDCtrl as SkillCDCtrl;
			if (skillCDCtrl.CooldownRound > 0)
			{
				ChangeActiveSkillCDData.RawSetActiveSkillReady(battleUnitDeadEvtParam.PerformData, _unit, iD);
			}
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId == _statusID && !(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			RawChangeAttributeCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.MotorValue, _changeValue);
			RawTriggerCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.StatusId == _statusID && !(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			RawRevertAttributeCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.MotorValue, _changeValue);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		if (_unit.BuffContainer.CheckHadBuff(_statusID))
		{
			RawRevertAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.MotorValue, _changeValue);
			RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 1, null, finishOnTrigger: false);
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		if (_unit.BuffContainer.CheckHadBuff(_statusID))
		{
			RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.MotorValue, _changeValue);
			RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		SkillStatus101 skillStatus = _unit.BuffContainer.GetStatus(_statusID) as SkillStatus101;
		if (index == 0)
		{
			skillStatus.AddMoveValue(_moveValue);
		}
		else
		{
			skillStatus.AddMoveValue(-_moveValue);
		}
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		SkillStatus101 skillStatus = _unit.BuffContainer.GetStatus(_statusID) as SkillStatus101;
		if (index == 0)
		{
			skillStatus.AddMoveValue(-_moveValue);
		}
		else
		{
			skillStatus.AddMoveValue(_moveValue);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
		_skillEventListener.RawRemoveListener(performData, 4);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
