using System.Collections.Generic;

public class Skill40088Buff : PassiveSkillCtrl
{
	private int _range = 1;

	private bool _isManhattan = true;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_range = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(4, OnUnitDead, this);
		_isManhattan = skill.Lv != 0;
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 4);
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.casterDynamicId != _unit.model.dynamicId)
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		GridRangeType gridRangeType = (_isManhattan ? GridRangeType.Manhattan : GridRangeType.Sudoku);
		List<BaseUnitCtrl> surroundingUnits = FindTargetHelper.GetSurroundingUnits(unitCtrl, _range, gridRangeType);
		for (int i = 0; i < surroundingUnits.Count; i++)
		{
			if (surroundingUnits.get_Item(i).model.dynamicId != battleUnitDeadEvtParam.victimDynamicId && _unit.model.IsEnemyForce(surroundingUnits.get_Item(i).model))
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, surroundingUnits.get_Item(i), _skill.skBase.BuffData.get_Item(0));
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
		_skillEventListener.RawRemoveListener(performData, 4);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
