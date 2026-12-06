using System.Collections.Generic;

public class Skill45259 : PassiveSkillCtrl
{
	private int _damageAddPercent;

	private int _damageAddMax;

	private int _distance;

	private StatusData _buffData;

	private SkillEventListener _skillEventListener;

	private List<GridVector> _surroundGrids;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_damageAddPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_damageAddMax = int.Parse(_skill.skBase.SkillParameter[2]);
		_distance = int.Parse(_skill.skBase.SkillParameter[0]);
		_buffData = skill.skBase.BuffData.get_Item(0);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(105, OnCheckDamageChange, this);
		_skillEventListener.AddEventInfo(4, OnUnitDead, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 105);
		_skillEventListener.RawAddListener(performData, 4);
		_surroundGrids = MapGridRange.CalcRange("1;" + _distance, 0, _unit.model);
		for (int i = 0; i < _surroundGrids.Count; i++)
		{
			_surroundGrids.get_Item(i).x += _unit.model.pos.x;
			_surroundGrids.get_Item(i).y += _unit.model.pos.y;
		}
	}

	private void OnCheckDamageChange(int id, IParam param)
	{
		DamageChangeParam damageChangeParam = param as DamageChangeParam;
		if (damageChangeParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			PreviewUnit previewUnit = damageChangeParam.PerformData.PreviewUnits.get_Item(damageChangeParam.AttackerId);
			previewUnit.DamageChangePercent -= GetNowdDamageChangePercent();
		}
	}

	private int GetNowdDamageChangePercent()
	{
		int num = 0;
		for (int i = 0; i < _surroundGrids.Count; i++)
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(_surroundGrids.get_Item(i));
			if (byPos != null && byPos.hasUnit && !byPos.hasDeadUnit && _unit.model != byPos.curUnit && !_unit.model.IsEnemyForce(byPos.curUnit))
			{
				num++;
			}
		}
		return (_damageAddPercent * num <= _damageAddMax) ? (_damageAddPercent * num) : _damageAddMax;
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		if (!unitCtrl.model.IsEnemyForce(_unit.model))
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, _unit, _buffData);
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
		_skillEventListener.RawRemoveListener(performData, 105);
		_skillEventListener.RawRemoveListener(performData, 4);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
