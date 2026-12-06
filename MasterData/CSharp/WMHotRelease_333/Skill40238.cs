using System.Collections.Generic;

public class Skill40238 : PassiveSkillCtrl
{
	private int _targetStatusId;

	private int _addMoveValue;

	private int _reduceLayer = 1;

	private SkillFlag _hasBuffFlag;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_targetStatusId = _skill.skBase.BuffData.get_Item(0).Id;
		_addMoveValue = int.Parse(_skill.skBase.SkillParameter[0]);
		_reduceLayer = int.Parse(_skill.skBase.SkillParameter[1]);
		_hasBuffFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_hasBuffFlag.SetFlag(flag: false);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.MoveValue, _addMoveValue);
		RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
		_hasBuffFlag.RawSetFlag(performData, value: true);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnStatusAdd(int eventId, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if ((!(onStatusAddParam.Target != null) || onStatusAddParam.Target.model.dynamicId == _dynamicId) && onStatusAddParam.StatusId == _targetStatusId && !_hasBuffFlag.GetFlag())
		{
			RawChangeAttributeCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.MoveValue, _addMoveValue);
			RawTriggerCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
			_hasBuffFlag.RawSetFlag(onStatusAddParam.PerformData, value: true);
		}
	}

	private void OnStatusEnd(int eventId, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if ((!(onStatusEndParam.Target != null) || onStatusEndParam.Target.model.dynamicId == _dynamicId) && onStatusEndParam.StatusId == _targetStatusId && _hasBuffFlag.GetFlag())
		{
			RawRevertAttributeCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.MoveValue, _addMoveValue);
			RawTriggerCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 1, null, finishOnTrigger: false);
			_hasBuffFlag.RawSetFlag(onStatusEndParam.PerformData, value: false);
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _unit.model.dynamicId || !_hasBuffFlag.GetFlag() || _unit.BuffContainer.GetStatus(_targetStatusId).GetLayer() < _reduceLayer || (battleUnitActEndAddBuff.Type != PerformProcessType.Attack && battleUnitActEndAddBuff.Type != PerformProcessType.Skill))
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
		if (skillTargets.Count >= 1)
		{
			EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
			enterExtraActionParam.Attacker = _unit;
			if (battleUnitActEndAddBuff.PerformData.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam))
			{
				RawReduceBuffLayerCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _targetStatusId, _reduceLayer);
			}
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		if (_hasBuffFlag.GetFlag())
		{
			RawRevertAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.MoveValue, _addMoveValue);
			RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 1, null, finishOnTrigger: false);
			_hasBuffFlag.RawSetFlag(performData, value: false);
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		if (!_hasBuffFlag.GetFlag() && _unit.BuffContainer.CheckHadBuff(_targetStatusId))
		{
			RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.MoveValue, _addMoveValue);
			RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
			_hasBuffFlag.RawSetFlag(performData, value: true);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_unit.model.IgnoreUnitBlock(ignoreUnitBlock: true);
		}
		else
		{
			_unit.model.IgnoreUnitBlock(ignoreUnitBlock: false);
		}
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_unit.model.IgnoreUnitBlock(ignoreUnitBlock: false);
		}
		else
		{
			_unit.model.IgnoreUnitBlock(ignoreUnitBlock: true);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_hasBuffFlag.Clear();
	}
}
