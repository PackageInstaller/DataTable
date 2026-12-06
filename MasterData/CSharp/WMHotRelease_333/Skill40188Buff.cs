using System.Collections.Generic;

public class Skill40188Buff : PassiveSkillCtrl
{
	private int _range;

	private int _count;

	private int _addPower = 1;

	private SkillEventListener _skillEventListener;

	private List<BaseUnitCtrl> _tempTargets = new List<BaseUnitCtrl>();

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_range = int.Parse(_skill.skBase.SkillParameter[0]);
		_count = int.Parse(_skill.skBase.SkillParameter[1]);
		_addPower = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(10, OnBattleTurnBegin, this);
		_skillEventListener.AddEventInfo(119, OnBeforeDeadUnitDestroy, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 10);
		_skillEventListener.RawAddListener(performData, 119);
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (battleTurnEvtParam.turn != _unit.model.unitForce)
		{
			return;
		}
		List<BaseUnitCtrl> surroundingUnits = FindTargetHelper.GetSurroundingUnits(_unit, _range);
		for (int i = 0; i < surroundingUnits.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = surroundingUnits.get_Item(i);
			if (baseUnitCtrl.model.ArmyTypes.Contains(ArmyType.Land) && _unit.model.IsEnemyForce(baseUnitCtrl.model))
			{
				_tempTargets.Add(baseUnitCtrl);
			}
		}
		if (_tempTargets.Count <= _count)
		{
			for (int j = 0; j < _tempTargets.Count; j++)
			{
				RawAddBuffCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, _tempTargets.get_Item(j), _skill.skBase.BuffData.get_Item(0));
			}
		}
		else
		{
			for (int k = 0; k < _count; k++)
			{
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(battleTurnEvtParam.PerformData);
				int randomInt = probabilityTriggerData.GetRandomInt(0, _tempTargets.Count);
				RawAddBuffCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, _tempTargets.get_Item(randomInt), _skill.skBase.BuffData.get_Item(0));
				_tempTargets.RemoveAt(randomInt);
			}
		}
		_tempTargets.Clear();
	}

	private void OnBeforeDeadUnitDestroy(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.casterDynamicId == _unit.model.dynamicId)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
			if (unitCtrl.BuffContainer.CheckHadBuff(_skill.skBase.BuffData.get_Item(0).Id))
			{
				ChargePowerData battleData = BattleDataPool.Inst.GetBattleData<ChargePowerData>();
				battleData.Init(_unit, 10025, _addPower);
				battleData.PreExcute();
				battleUnitDeadEvtParam.PerformData.AppendPerform(battleData);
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
		_skillEventListener.RawRemoveListener(performData, 10);
		_skillEventListener.RawRemoveListener(performData, 119);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
