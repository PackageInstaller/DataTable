using System.Collections.Generic;

public class Skill45121 : PassiveSkillCtrl
{
	private int _subPercent = 20;

	private int _distance = 3;

	private int _buffId = -1;

	private StatusData _buffData;

	private SkillEventListener _skillEventListener;

	private SkillSearchUnitAroundPos _searchComponent;

	private Dictionary<int, int> _hadBuffTarget = new Dictionary<int, int>();

	private List<BaseUnitModel> _allSearchList = new List<BaseUnitModel>();

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_subPercent = int.Parse(skill.skBase.SkillParameter[0]);
		_buffData = skill.skBase.BuffData.get_Item(0);
		_buffId = _buffData.Id;
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(3, OnUnitReachGrid, this);
		_skillEventListener.AddEventInfo(8, OnRoleEnter, this);
		_skillEventListener.AddEventInfo(4, OnUnitDead, this);
		_skillEventListener.AddEventInfo(119, OnBeforeDeadUnitDestroy, this);
		_searchComponent = new SkillSearchUnitAroundPos(_distance, isManhattan: true);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 3);
		_skillEventListener.RawAddListener(performData, 8);
		_skillEventListener.RawAddListener(performData, 4);
		_skillEventListener.RawAddListener(performData, 119);
		CheckAllUnit(performData);
	}

	private void CheckAllUnit(PerformData performData)
	{
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(_unit.model.unitForce);
		for (int i = 0; i < allAliveEnemy.Count; i++)
		{
			EnemyCheckAddOrRemoveBuff(performData, allAliveEnemy.get_Item(i));
		}
	}

	private void RemoveAllBuff(PerformData performData)
	{
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(_unit.model.unitForce);
		for (int i = 0; i < allAliveEnemy.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveEnemy.get_Item(i);
			if ((baseUnitCtrl.model.ArmySoldier == ArmySoldier.AirAttacker || baseUnitCtrl.model.ArmySoldier == ArmySoldier.AirBomber) && baseUnitCtrl.BuffContainer.CheckHadBuff(_buffId))
			{
				RawRemoveBuffCommand.CreateAndExcute(performData, baseUnitCtrl, null, _buffId);
			}
		}
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.dynamicId != _dynamicId && battleReachGridEvtParam.isChangePos)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
			if (UnitForcesManager.Inst.IsEnemy(_unit.model.unitForce, unitCtrl.model.unitForce))
			{
				EnemyCheckAddOrRemoveBuff(battleReachGridEvtParam.PerformData, unitCtrl);
			}
			else if (unitCtrl.model.BattleGroup == BattleGroup.Liegong)
			{
				CheckAllUnit(battleReachGridEvtParam.PerformData);
			}
		}
	}

	private void OnRoleEnter(int id, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtParam.DynamicId);
		if (UnitForcesManager.Inst.IsEnemy(_unit.model.unitForce, unitCtrl.model.unitForce))
		{
			EnemyCheckAddOrRemoveBuff(battleRoleEnterEvtParam.PerformData, unitCtrl);
		}
		else
		{
			if (unitCtrl.model.BattleGroup != BattleGroup.Liegong)
			{
				return;
			}
			List<BaseUnitModel> list = _searchComponent.OnSearchUnitModel(unitCtrl.model.pos);
			for (int i = 0; i < list.Count; i++)
			{
				BaseUnitModel baseUnitModel = list.get_Item(i);
				if (UnitForcesManager.Inst.IsEnemy(unitCtrl.model.unitForce, baseUnitModel.unitForce) && (baseUnitModel.ArmySoldier == ArmySoldier.AirAttacker || baseUnitModel.ArmySoldier == ArmySoldier.AirBomber))
				{
					BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(baseUnitModel.dynamicId);
					if (!unitCtrl2.BuffContainer.CheckHadBuff(_buffId))
					{
						RawAddBuffCommand.CreateAndExcute(battleRoleEnterEvtParam.PerformData, _unit, unitCtrl2, _buffData);
					}
				}
			}
		}
	}

	private void OnUnitDead(int eventId, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		if (unitCtrl.model.BattleGroup != BattleGroup.Liegong)
		{
			return;
		}
		_allSearchList.Clear();
		_allSearchList.AddRange(_searchComponent.OnSearchUnitModel(unitCtrl.model.pos));
		for (int i = 0; i < _allSearchList.Count; i++)
		{
			BaseUnitModel baseUnitModel = _allSearchList.get_Item(i);
			if (UnitForcesManager.Inst.IsEnemy(unitCtrl.model.unitForce, baseUnitModel.unitForce))
			{
				BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(baseUnitModel.dynamicId);
				EnemyCheckAddOrRemoveBuff(battleUnitDeadEvtParam.PerformData, unitCtrl2);
			}
		}
	}

	private void OnBeforeDeadUnitDestroy(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.victimDynamicId != _dynamicId)
		{
			return;
		}
		List<BaseUnitCtrl> allAliveUnitByTypeWithoutSelf = UnitManager.Inst.GetAllAliveUnitByTypeWithoutSelf(_unit.model.unitForce, _dynamicId);
		foreach (BaseUnitCtrl item in allAliveUnitByTypeWithoutSelf)
		{
			if (item.skillCtrl == null || item.skillCtrl.GetPassiveSkill(45121) == null)
			{
				continue;
			}
			return;
		}
		RemoveAllBuff(battleUnitDeadEvtParam.PerformData);
	}

	private void EnemyCheckAddOrRemoveBuff(PerformData performData, BaseUnitCtrl unit)
	{
		if (unit.model.ArmySoldier != ArmySoldier.AirAttacker && unit.model.ArmySoldier != ArmySoldier.AirBomber)
		{
			return;
		}
		List<BaseUnitModel> list = _searchComponent.OnSearchUnitModel(unit.model.pos);
		bool flag = false;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).BattleGroup == BattleGroup.Liegong)
			{
				flag = true;
				break;
			}
		}
		bool flag2 = unit.BuffContainer.CheckHadBuff(_buffId);
		if (flag)
		{
			if (!flag2)
			{
				RawAddBuffCommand.CreateAndExcute(performData, _unit, unit, _buffData);
			}
		}
		else if (flag2)
		{
			RawRemoveBuffCommand.CreateAndExcute(performData, unit, null, _buffId);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		RemoveAllBuff(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		CheckAllUnit(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 3);
		_skillEventListener.RawRemoveListener(performData, 8);
		_skillEventListener.RawRemoveListener(performData, 4);
		_skillEventListener.RawRemoveListener(performData, 119);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
