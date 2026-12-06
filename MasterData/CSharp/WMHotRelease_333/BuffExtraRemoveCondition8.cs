using System.Collections.Generic;

public class BuffExtraRemoveCondition8 : BuffExtraRemoveCondition
{
	private string _unitCheckType = "0";

	private int _unitCheckRange;

	private BaseUnitModel _self;

	private SkillSearchUnitAroundPos _searchComponent;

	public override void Init(int buffCasterId, int statusId, int targetDynamicId, MapGridItemCtrl gridTarget, string param)
	{
		base.Init(buffCasterId, statusId, targetDynamicId, gridTarget, param);
		string[] array = param.Split('_');
		_unitCheckType = array[0];
		_unitCheckRange = int.Parse(array[1]);
		_self = UnitManager.Inst.GetUnitCtrl(_targetDynamicId).model;
		InitEventListenerInfo(3, OnUnitReachGrid, this);
		InitEventListenerInfo(8, OnRoleEnter, this);
	}

	public override void Active(PerformData data)
	{
		AddEventListener(data, 3);
		AddEventListener(data, 8);
	}

	public override void InActive(PerformData data)
	{
		RemoveEventListener(data, 3);
		RemoveEventListener(data, 8);
	}

	public override void Clear()
	{
		base.Clear();
		_unitCheckType = "0";
		_unitCheckRange = 0;
		_self = null;
		_searchComponent.OnClear();
		_searchComponent = null;
	}

	private void OnUnitReachGrid(int eventId, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
		if (_targetDynamicId == battleReachGridEvtParam.dynamicId)
		{
			if (AfterSelfMoveCheck())
			{
				RemoveBuff(battleReachGridEvtParam.PerformData);
			}
		}
		else if (CheckEnterUnit(unitCtrl.model))
		{
			RemoveBuff(battleReachGridEvtParam.PerformData);
		}
	}

	private void OnRoleEnter(int eventId, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtParam.DynamicId);
		if (CheckEnterUnit(unitCtrl.model))
		{
			RemoveBuff(battleRoleEnterEvtParam.PerformData);
		}
	}

	private bool LimitedUnitInHaloRange(GridVector unitPos)
	{
		int num = _self.pos.ManhattanDistanceTo(unitPos);
		return num <= _unitCheckRange;
	}

	private bool CheckEnterUnit(BaseUnitModel unit)
	{
		if (unit.dynamicId == _targetDynamicId)
		{
			return false;
		}
		switch (_unitCheckType)
		{
		case "1":
			if (!_self.IsEnemyForce(unit))
			{
				return false;
			}
			break;
		case "2":
			if (_self.unitForce != unit.unitForce)
			{
				return false;
			}
			break;
		default:
			return false;
		case "0":
			break;
		}
		return LimitedUnitInHaloRange(unit.pos);
	}

	private bool AfterSelfMoveCheck()
	{
		if (_searchComponent == null)
		{
			_searchComponent = new SkillSearchUnitAroundPos(_unitCheckRange, isManhattan: true);
		}
		bool result = false;
		List<BaseUnitModel> list = _searchComponent.OnSearchUnitModel(_self.pos);
		for (int i = 0; i < list.Count; i++)
		{
			if (CheckEnterUnit(list.get_Item(i)))
			{
				result = true;
				break;
			}
		}
		return result;
	}
}
