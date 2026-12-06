using System.Collections.Generic;

public class Skill45155 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(59, OnAfterDamage, this);
		_skillEventListener.AddEventInfo(3, OnUnitReachGrid, this);
		_unit.model.IgnoreUnitBlock(ignoreUnitBlock: true);
		_unit.model.IgnoreUnitOnGrid(ignoreUnitOnGrid: true);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_unit.BuffContainer.AddPassiveTag(BuffTag.ImmuneSystemCrash);
		_skillEventListener.RawAddListener(performData, 59);
		_skillEventListener.RawAddListener(performData, 3);
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.damageType != DamageType.AttackBackDamage && onAfterDamageEventParam.damageType != DamageType.DotDamage && onAfterDamageEventParam.target.model.dynamicId == _dynamicId)
		{
			RawAddBuffCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.dynamicId != _dynamicId)
		{
			return;
		}
		List<GridVector> list = GridPathHelper.FindPathIgnoreUnit(_unit, battleReachGridEvtParam.leavePos, battleReachGridEvtParam.toPos, 0);
		for (int i = 0; i < list.Count; i++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(list.get_Item(i));
			if (byPos.hasUnit && byPos.curUnit.dynamicId != _dynamicId)
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId, onlyAlive: true);
				RawUnitDeadCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, unitCtrl, _dynamicId, DamageType.None, forceDead: true);
			}
		}
		List<GridVector> curOccupyGrids = _unit.model.curOccupyGrids;
		for (int j = 0; j < curOccupyGrids.Count; j++)
		{
			MapGridItemCtrl byPos2 = MapGridLayout.inst.GetByPos(curOccupyGrids.get_Item(j));
			if (byPos2.hasUnit && byPos2.curUnit.dynamicId != _dynamicId && !byPos2.curUnit.IsDead)
			{
				BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(byPos2.curUnit.dynamicId, onlyAlive: true);
				RawUnitDeadCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, unitCtrl2, _dynamicId, DamageType.None, forceDead: true);
			}
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		_unit.BuffContainer.RemovePassiveTag(BuffTag.ImmuneSystemCrash);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		_unit.BuffContainer.AddPassiveTag(BuffTag.ImmuneSystemCrash);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 59);
		_skillEventListener.RawRemoveListener(performData, 3);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
