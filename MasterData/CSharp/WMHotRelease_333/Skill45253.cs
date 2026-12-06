using System.Collections.Generic;

public class Skill45253 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	private Dictionary<int, int> _summonUnit = new Dictionary<int, int>();

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(10, OnBattleTurnBegin, this);
		_skillEventListener.AddEventInfo(8, OnRoleEnter, this);
		_skillEventListener.AddEventInfo(4, OnUnitDead, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 10);
		_skillEventListener.RawAddListener(performData, 8);
		_skillEventListener.RawAddListener(performData, 4);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 10);
		_skillEventListener.RawRemoveListener(performData, 8);
		_skillEventListener.RawRemoveListener(performData, 4);
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (battleTurnEvtParam.turn != _unit.model.unitForce)
		{
			return;
		}
		List<BaseUnitCtrl> surroundingUnits = FindTargetHelper.GetSurroundingUnits(_unit, 1, GridRangeType.Sudoku);
		for (int i = 0; i < surroundingUnits.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = surroundingUnits.get_Item(i);
			if (baseUnitCtrl.model.ArmyTypes.Contains(ArmyType.Land) && baseUnitCtrl.model.IsEnemyForce(_unit.model))
			{
				return;
			}
		}
		List<BaseUnitCtrl> allAliveUnitByTypeWithoutSelf = UnitManager.Inst.GetAllAliveUnitByTypeWithoutSelf(_unit.model.unitForce, _dynamicId);
		for (int j = 0; j < allAliveUnitByTypeWithoutSelf.Count; j++)
		{
			BaseUnitCtrl baseUnitCtrl2 = allAliveUnitByTypeWithoutSelf.get_Item(j);
			if (baseUnitCtrl2.model.ArmyTypes.Contains(ArmyType.Land))
			{
				RawAddBuffCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, baseUnitCtrl2, _skill.skBase.BuffData.get_Item(0));
			}
		}
	}

	private void OnRoleEnter(int id, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		if (battleRoleEnterEvtParam.SkillId == 45252)
		{
			_summonUnit.Add(battleRoleEnterEvtParam.DynamicId, 1);
		}
	}

	public void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (_summonUnit.ContainsKey(battleUnitDeadEvtParam.victimDynamicId))
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
			TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
			battleData.IntValue = battleUnitDeadEvtParam.victimDynamicId;
			RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, battleData, finishOnTrigger: false);
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (_summonUnit.ContainsKey(param.IntValue))
		{
			_summonUnit.Remove(param.IntValue);
		}
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		if (!_summonUnit.ContainsKey(param.IntValue))
		{
			_summonUnit.Add(param.IntValue, 1);
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
