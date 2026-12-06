using System.Collections.Generic;

public class Skill40147 : PassiveSkillCtrl
{
	private int _range = 2;

	private int _friendCount = 3;

	private int _power = 1;

	private int _statusId = 98;

	private SkillSearchUnitAroundPos _searchComponent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_range = int.Parse(_skill.skBase.SkillParameter[0]);
		_friendCount = int.Parse(_skill.skBase.SkillParameter[1]);
		_power = int.Parse(_skill.skBase.SkillParameter[2]);
		_searchComponent = new SkillSearchUnitAroundPos(_range, isManhattan: true);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(57, OnBeforeSearchTarget, this);
		_skillEventListener.AddEventInfo(132, OnGridStatusEnd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 57);
		_skillEventListener.RawAddListener(performData, 132);
	}

	private void OnBeforeSearchTarget(int id, IParam param)
	{
		BeforeSearchPararm beforeSearchPararm = param as BeforeSearchPararm;
		if (!_unit.model.IsEnemyForce(beforeSearchPararm.Attacker))
		{
			return;
		}
		List<int> list = _searchComponent.OnSearch(_unit.model.pos);
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(list.get_Item(i));
			if (!_unit.model.IsEnemyForce(unitCtrl.model))
			{
				num++;
			}
		}
		if (num >= _friendCount)
		{
			beforeSearchPararm.LaterUnit.Add(_unit.model.dynamicId, _unit);
		}
	}

	private void OnGridStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.StatusId == _statusId && onStatusEndParam.StatusAttackerId == _unit.model.dynamicId && onStatusEndParam.GridTarget != null && onStatusEndParam.GridTarget.hasUnit && !onStatusEndParam.GridTarget.curUnit.IsDead)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(onStatusEndParam.GridTarget.curUnit.dynamicId);
			RawAddBuffCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit, unitCtrl, _skill.skBase.BuffData.get_Item(0));
			if (!_unit.model.IsEnemyForce(unitCtrl.model) && _unit.model.ActiveSkill.Count == 2 && _unit.model.ActiveSkill.get_Item(1).skBase.CDType != SkillCDType.CD)
			{
				ChargePowerData.RawChargePower(onStatusEndParam.PerformData, _unit, _unit.model.ActiveSkill.get_Item(1).ID, _power);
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
		_skillEventListener.RawRemoveListener(performData, 57);
		_skillEventListener.RawRemoveListener(performData, 132);
	}

	public override void Clear()
	{
		base.Clear();
		_searchComponent.OnClear();
		_skillEventListener.Clear();
	}
}
