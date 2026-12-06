using System.Collections.Generic;

public class HaloOnUnit
{
	private BaseUnitCtrl _haloOwner;

	private SkillInfo _skillInfo;

	private AddBufForTarget _addBufForTarget;

	public HaloOnUnit(SkillInfo skillInfo, BaseUnitCtrl owner, AddBufForTarget addBufForTarget)
	{
		_skillInfo = skillInfo;
		_haloOwner = owner;
		_addBufForTarget = addBufForTarget;
		BattleEventSystem.Inst.AddEventListener(3, OnEventReach, this);
	}

	private void AddBuffForAllTargetsInRange()
	{
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_haloOwner.model, _skillInfo.skBase, _haloOwner.model.pos);
		_addBufForTarget(skillTargets);
	}

	private void AddBuffInRange(BaseUnitCtrl target)
	{
		if (SkillTargetsHelper.IsSkillTarget(_haloOwner.model, _skillInfo.skBase, _haloOwner.model.pos, target))
		{
			_addBufForTarget(new List<BaseUnitCtrl> { target });
		}
	}

	public void Excute(BaseUnitCtrl target)
	{
		_haloOwner = target;
		AddBuffForAllTargetsInRange();
	}

	public void OnDisable()
	{
		BattleEventSystem.Inst.RemoveEventListener(3, OnEventReach, this);
	}

	private void OnEventReach(int eventId, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		GridVector leavePos = battleReachGridEvtParam.leavePos;
		List<GridVector> grids = battleReachGridEvtParam.grids;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
		if (battleReachGridEvtParam.dynamicId == _haloOwner.model.dynamicId)
		{
			AddBuffForAllTargetsInRange();
		}
		else
		{
			AddBuffInRange(unitCtrl);
		}
	}
}
