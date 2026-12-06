using System.Collections.Generic;
using UnityEngine;

public class Skill45223 : PassiveSkillCtrl
{
	private int _percent;

	private int _coreId;

	private SkillEventListener _skillEventListener;

	private List<GridVector> _surroundGrids;

	private List<MapGridItemCtrl> _canStayGrid = new List<MapGridItemCtrl>();

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_percent = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_skillEventListener.AddEventInfo(119, OnBeforeDeadUnitDestroy, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 0);
		_skillEventListener.RawAddListener(performData, 119);
		BigCrabAnimGroup bigCrabAnimGroup = BaseBattleScene.inst.unitAnimGroup as BigCrabAnimGroup;
		BaseUnitView core = bigCrabAnimGroup.GetCore();
		_coreId = core.model.dynamicId;
		_surroundGrids = MapGridRange.CalcRange("1;3", 0, _unit.model);
		for (int i = 0; i < _surroundGrids.Count; i++)
		{
			_surroundGrids.get_Item(i).x += _unit.model.pos.x;
			_surroundGrids.get_Item(i).y += _unit.model.pos.y;
		}
	}

	private void OnBattleRound(int eventId, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		int value = Mathf.FloorToInt((float)((int)_unit.model.MaxHp * _percent) * 0.01f);
		RawPassiveRepairCommand.CreateAndExcute(battleRoundEvtParam.PerformData, _unit, _unit, value, onlyArmor: false);
	}

	private void OnBeforeDeadUnitDestroy(int eventId, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.victimDynamicId != _unit.model.dynamicId)
		{
			return;
		}
		for (int i = 0; i < _surroundGrids.Count; i++)
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(_surroundGrids.get_Item(i));
			if (byPos != null && !byPos.hasUnit && !byPos.hasDeadUnit && byPos.data.HasEffect(GridEffect.DX01))
			{
				_canStayGrid.Add(byPos);
			}
		}
		if (_canStayGrid.Count == 0)
		{
			return;
		}
		if (_canStayGrid.Count <= 2)
		{
			for (int j = 0; j < _canStayGrid.Count; j++)
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, _canStayGrid.get_Item(j), _skill.skBase.BuffData.get_Item(0));
			}
		}
		else
		{
			for (int k = 0; k < 2; k++)
			{
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(battleUnitDeadEvtParam.PerformData);
				int randomInt = probabilityTriggerData.GetRandomInt(0, _canStayGrid.Count);
				RawAddBuffCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, _canStayGrid.get_Item(randomInt), _skill.skBase.BuffData.get_Item(0));
				_canStayGrid.RemoveAt(randomInt);
			}
		}
		_canStayGrid.Clear();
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
		_skillEventListener.RawRemoveListener(performData, 0);
		_skillEventListener.RawRemoveListener(performData, 119);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
