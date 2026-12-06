using UnityEngine;

public class Skill40039Buff : PassiveSkillCtrl
{
	private int _statusID;

	private int _percent;

	private int _moveValue;

	private int _changeValue;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusID = int.Parse(_skill.skBase.SkillParameter[0]);
		_percent = int.Parse(_skill.skBase.SkillParameter[1]);
		_moveValue = int.Parse(_skill.skBase.SkillParameter[2]);
		_changeValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.WeaponForce) * _percent) * 0.01f);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
		_skillEventListener.AddEventInfo(49, OnBeforePerformCheck, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
		_skillEventListener.RawAddListener(performData, 49);
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId == _statusID && !(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			RawChangeAttributeCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.WeaponForce, _changeValue);
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.StatusId == _statusID && onStatusEndParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			RawRevertAttributeCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.WeaponForce, _changeValue);
		}
	}

	private void OnBeforePerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == _unit.model.dynamicId && (performCheckParam.Type == PerformProcessType.Attack || performCheckParam.Type == PerformProcessType.Skill) && _unit.BuffContainer.CheckHadBuff(_statusID))
		{
			ExtraMoveEventParam extraMoveEventParam = new ExtraMoveEventParam();
			extraMoveEventParam.SkillId = _skill.ID;
			extraMoveEventParam.Attacker = _unit;
			extraMoveEventParam.MoveValue = _moveValue;
			performCheckParam.PerformData.AddExtraAction(BattleStateType.ExtraMovePerformState, extraMoveEventParam);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		if (_unit.BuffContainer.CheckHadBuff(_statusID))
		{
			RawRevertAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.WeaponForce, _changeValue);
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		if (_unit.BuffContainer.CheckHadBuff(_statusID))
		{
			RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.WeaponForce, _changeValue);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
		_skillEventListener.RawRemoveListener(performData, 49);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
