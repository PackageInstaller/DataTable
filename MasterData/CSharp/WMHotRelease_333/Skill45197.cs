using System.Collections.Generic;

public class Skill45197 : PassiveSkillCtrl
{
	private int _distance;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_distance = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(119, OnBeforeDeadUnitDestroy, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 119);
	}

	private void OnBeforeDeadUnitDestroy(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.victimDynamicId != _unit.model.dynamicId)
		{
			return;
		}
		List<GridVector> sudokuGrids = GridVectorHelper.GetSudokuGrids(_distance, _unit.model.pos);
		for (int i = 0; i < _skill.skBase.BuffData.Count; i++)
		{
			for (int j = 0; j < sudokuGrids.Count; j++)
			{
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(sudokuGrids.get_Item(j));
				if (byPos != null && byPos.data.isAttackRange)
				{
					RawAddBuffCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, byPos, _skill.skBase.BuffData.get_Item(i));
				}
			}
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 119);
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
		_skillEventListener.Clear();
	}
}
