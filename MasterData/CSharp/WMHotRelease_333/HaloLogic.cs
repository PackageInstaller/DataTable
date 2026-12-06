using System;
using System.Collections.Generic;
using UnityEngine;

public class HaloLogic : BaseSkillLogic
{
	private int _range = 1;

	private string _rangeType = "0";

	private Dictionary<ArmyType, int> _targetArmyType = new Dictionary<ArmyType, int>();

	private Dictionary<BattleGroup, int> _targetBattleGroup = new Dictionary<BattleGroup, int>();

	private Dictionary<ArmySoldier, int> _targetArmySoldier = new Dictionary<ArmySoldier, int>();

	private Dictionary<ArmySpecify, int> _targetArmySpecify = new Dictionary<ArmySpecify, int>();

	private Dictionary<DefenceArea, int> _targetDefenceArea = new Dictionary<DefenceArea, int>();

	private string _targetType = "0";

	private int _buffId = -1;

	private SkillSearchUnitAroundPos _searchComponent;

	private List<BaseUnitCtrl> _tempTargets = new List<BaseUnitCtrl>();

	private Dictionary<string, BaseSkillLogic> _enterLogicDic = new Dictionary<string, BaseSkillLogic>();

	private Dictionary<string, BaseSkillLogic> _leaveLogicDic = new Dictionary<string, BaseSkillLogic>();

	private bool _hadSkillDriver;

	private BasePassiveSkillDriver _enterSkillDriver;

	private BasePassiveSkillDriver _leaveSkillDriver;

	private SkillEventListener _skillEventListener;

	private List<BaseUnitCtrl> _tempTargetsInHalo = new List<BaseUnitCtrl>();

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		InitHalo(data);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(3, OnEventReach, this);
		_skillEventListener.AddEventInfo(4, OnUnitDead, this);
		_skillEventListener.AddEventInfo(8, OnRoleEnter, this);
	}

	private void InitHalo(SkillPerformData data)
	{
		_rangeType = data.SkillParamDic.get_Item("range_type").ToString();
		_range = int.Parse(data.SkillParamDic.get_Item("range").ToString());
		_targetType = data.SkillParamDic.get_Item("target_type").ToString();
		if (data.SkillParamDic.ContainsKey("buff_id"))
		{
			_buffId = int.Parse(data.SkillParamDic.get_Item("buff_id").ToString());
		}
		if (data.SkillParamDic.ContainsKey("target_army_type"))
		{
			string[] array = data.SkillParamDic.get_Item("target_army_type").ToString().Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				_targetArmyType.Add((ArmyType)int.Parse(array[i]), 1);
			}
		}
		if (data.SkillParamDic.ContainsKey("target_army_soldier"))
		{
			string[] array2 = data.SkillParamDic.get_Item("target_army_soldier").ToString().Split(',');
			for (int j = 0; j < array2.Length; j++)
			{
				_targetArmySoldier.Add((ArmySoldier)int.Parse(array2[j]), 1);
			}
		}
		if (data.SkillParamDic.ContainsKey("target_army_specify"))
		{
			string[] array3 = data.SkillParamDic.get_Item("target_army_specify").ToString().Split(',');
			for (int k = 0; k < array3.Length; k++)
			{
				_targetArmySpecify.Add((ArmySpecify)int.Parse(array3[k]), 1);
			}
		}
		if (data.SkillParamDic.ContainsKey("target_battle_group"))
		{
			string[] array4 = data.SkillParamDic.get_Item("target_battle_group").ToString().Split(',');
			for (int l = 0; l < array4.Length; l++)
			{
				_targetBattleGroup.Add((BattleGroup)int.Parse(array4[l]), 1);
			}
		}
		if (data.SkillParamDic.ContainsKey("target_defence_area"))
		{
			string[] array5 = data.SkillParamDic.get_Item("target_defence_area").ToString().Split(',');
			for (int m = 0; m < array5.Length; m++)
			{
				_targetDefenceArea.Add((DefenceArea)int.Parse(array5[m]), 1);
			}
		}
		if (_searchComponent == null && (_rangeType == "0" || _rangeType == "1"))
		{
			bool isManhattan = _rangeType != "0";
			_searchComponent = new SkillSearchUnitAroundPos(_range, isManhattan);
		}
		if (PerformData.SkillParamDic.ContainsKey("skill_driver"))
		{
			_hadSkillDriver = true;
			InitHadSkillDriver();
		}
		else
		{
			InitNoSkillDriver();
		}
	}

	private void InitNoSkillDriver()
	{
		Dictionary<string, object> dictionary = PerformData.SkillParamDic.get_Item("enter_node_arr") as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			SkillPerformData skillPerformData = new SkillPerformData(item.Value, PerformData.SkillId, PerformData.SkillLv, PerformData.SkillType);
			BaseSkillLogic baseSkillLogic = Activator.CreateInstance(Type.GetType(skillPerformData.SkillPerformName)) as BaseSkillLogic;
			baseSkillLogic.Init(skillPerformData, _unit, _grid);
			_enterLogicDic.Add(skillPerformData.Id, baseSkillLogic);
		}
		Dictionary<string, object> dictionary2 = PerformData.SkillParamDic.get_Item("leave_node_arr") as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item2 in dictionary2)
		{
			SkillPerformData skillPerformData2 = new SkillPerformData(item2.Value, PerformData.SkillId, PerformData.SkillLv, PerformData.SkillType);
			BaseSkillLogic baseSkillLogic2 = Activator.CreateInstance(Type.GetType(skillPerformData2.SkillPerformName)) as BaseSkillLogic;
			baseSkillLogic2.Init(skillPerformData2, _unit, _grid);
			_leaveLogicDic.Add(skillPerformData2.Id, baseSkillLogic2);
		}
	}

	private void InitHadSkillDriver()
	{
		Dictionary<string, object> dictionary = PerformData.SkillParamDic.get_Item("skill_driver") as Dictionary<string, object>;
		string typeName = dictionary.get_Item("name").ToString();
		Dictionary<string, object> nodeInfo = PerformData.SkillParamDic.get_Item("enter_node_arr") as Dictionary<string, object>;
		_enterSkillDriver = Activator.CreateInstance(Type.GetType(typeName)) as BasePassiveSkillDriver;
		_enterSkillDriver.DriverStart(_unit, _grid, PerformData.SkillId, PerformData.SkillLv, PerformData.SkillType, dictionary, nodeInfo);
		Dictionary<string, object> nodeInfo2 = PerformData.SkillParamDic.get_Item("leave_node_arr") as Dictionary<string, object>;
		_leaveSkillDriver = Activator.CreateInstance(Type.GetType(typeName)) as BasePassiveSkillDriver;
		_leaveSkillDriver.DriverStart(_unit, _grid, PerformData.SkillId, PerformData.SkillLv, PerformData.SkillType, dictionary, nodeInfo2);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		GridVector pos = ((!(inputData.Target == null)) ? _unit.model.pos : inputData.GridTarget.gridPos);
		GetTargetsInHalo(pos);
		for (int i = 0; i < _tempTargets.Count; i++)
		{
			BaseUnitCtrl target = _tempTargets.get_Item(i);
			ExcuteEnterLogic(data, target);
		}
		_tempTargets.Clear();
		_skillEventListener.RawAddListener(data, 3);
		_skillEventListener.RawAddListener(data, 4);
		_skillEventListener.RawAddListener(data, 8);
		return PerformData.NextPerform[0];
	}

	private void GetTargetsInHalo(GridVector pos)
	{
		_tempTargets.Clear();
		if (_rangeType == "0" || _rangeType == "1")
		{
			List<int> list = _searchComponent.OnSearch(pos);
			for (int i = 0; i < list.Count; i++)
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(list.get_Item(i));
				if ((!(_unit != null) || unitCtrl.model.dynamicId != _unit.model.dynamicId) && CheckTargetValid(unitCtrl))
				{
					_tempTargets.Add(unitCtrl);
				}
			}
			if (_grid != null && _targetType == "2" && _grid.hasUnit)
			{
				BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(_grid.curUnit.dynamicId);
				if (CheckTargetValid(unitCtrl2))
				{
					_tempTargets.Add(unitCtrl2);
				}
			}
			if (_unit != null && _targetType == "2")
			{
				_tempTargets.Add(_unit);
			}
			return;
		}
		List<BaseUnitCtrl> allAliveUnitCtrls = UnitManager.Inst.GetAllAliveUnitCtrls(-1, exceptBlock: true);
		for (int j = 0; j < allAliveUnitCtrls.Count; j++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveUnitCtrls.get_Item(j);
			if (_unit != null && baseUnitCtrl.model.dynamicId == _unit.model.dynamicId && _targetType == "2")
			{
				_tempTargets.Add(baseUnitCtrl);
			}
			else if (CheckTargetValid(baseUnitCtrl))
			{
				_tempTargets.Add(baseUnitCtrl);
			}
		}
	}

	private void OnRoleEnter(int id, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtParam.DynamicId);
		if (CheckTargetValid(unitCtrl) && CheckInRange(unitCtrl.model.pos))
		{
			PerformData performData = battleRoleEnterEvtParam.PerformData;
			ExcuteEnterLogic(performData, unitCtrl);
		}
	}

	private void OnEventReach(int eventId, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (!battleReachGridEvtParam.isChangePos)
		{
			return;
		}
		if (_unit != null && battleReachGridEvtParam.dynamicId == _unit.model.dynamicId)
		{
			OnHaloOwnerMove(battleReachGridEvtParam.PerformData, battleReachGridEvtParam.leavePos, battleReachGridEvtParam.toPos);
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
		if (!CheckTargetValid(unitCtrl))
		{
			return;
		}
		bool flag = CheckInRange(battleReachGridEvtParam.leavePos);
		bool flag2 = CheckInRange(battleReachGridEvtParam.toPos);
		if (!flag || !flag2)
		{
			if (flag && !flag2)
			{
				ExcuteLeaveLogic(battleReachGridEvtParam.PerformData, unitCtrl);
			}
			else if (!flag && flag2)
			{
				ExcuteEnterLogic(battleReachGridEvtParam.PerformData, unitCtrl);
			}
		}
	}

	private void OnUnitDead(int eventId, IParam param)
	{
	}

	private bool CheckTargetValid(BaseUnitCtrl target)
	{
		if (!CheckTargetType(target))
		{
			return false;
		}
		if (!CheckTargetArmyType(target))
		{
			return false;
		}
		if (!CheckTargetArmySoldier(target))
		{
			return false;
		}
		if (!CheckTargetArmySpecify(target))
		{
			return false;
		}
		if (!CheckTargetBattleGroup(target))
		{
			return false;
		}
		if (!CheckTargetDefenseArea(target))
		{
			return false;
		}
		return true;
	}

	private void ExcuteEnterLogic(PerformData data, BaseUnitCtrl target)
	{
		if (_hadSkillDriver)
		{
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Attacker = _unit;
			battleData.GridAttacker = _grid;
			battleData.Target = target;
			_enterSkillDriver.DriverExcute(data, battleData);
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
		else if (_enterLogicDic.Count > 0)
		{
			NodeInputData battleData2 = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData2.Attacker = _unit;
			battleData2.GridAttacker = _grid;
			battleData2.Target = target;
			string text = "0";
			do
			{
				text = _enterLogicDic.get_Item(text).Excute(data, battleData2);
			}
			while (!(text == "-1") && CheckNextPerformId(_enterLogicDic, text));
			BattleDataPool.Inst.ClearBattleData(battleData2);
		}
	}

	private void ExcuteLeaveLogic(PerformData data, BaseUnitCtrl target)
	{
		if (_hadSkillDriver)
		{
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Attacker = _unit;
			battleData.GridAttacker = _grid;
			battleData.Target = target;
			_leaveSkillDriver.DriverExcute(data, battleData);
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
		else if (_leaveLogicDic.Count > 0)
		{
			NodeInputData battleData2 = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData2.Attacker = _unit;
			battleData2.GridAttacker = _grid;
			battleData2.Target = target;
			string text = "0";
			do
			{
				text = _leaveLogicDic.get_Item(text).Excute(data, battleData2);
			}
			while (!(text == "-1") && CheckNextPerformId(_leaveLogicDic, text));
			BattleDataPool.Inst.ClearBattleData(battleData2);
		}
	}

	private bool CheckInRange(GridVector targetPos)
	{
		if (_rangeType == "2")
		{
			return true;
		}
		GridVector gridVector = ((_grid != null) ? _grid.gridPos : _unit.model.pos);
		int num = targetPos.ManhattanDistanceTo(gridVector);
		if (_rangeType == "0")
		{
			if (num <= _range)
			{
				return true;
			}
			int num2 = Mathf.Abs(targetPos.x - gridVector.x);
			int num3 = Mathf.Abs(targetPos.y - gridVector.y);
			return num2 <= _range && num3 <= _range;
		}
		return num <= _range;
	}

	private bool CheckTargetArmyType(BaseUnitCtrl target)
	{
		if (_targetArmyType.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < target.model.ArmyTypes.Count; i++)
		{
			ArmyType key = target.model.ArmyTypes.get_Item(i);
			if (_targetArmyType.ContainsKey(key))
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckTargetBattleGroup(BaseUnitCtrl target)
	{
		if (_targetBattleGroup.Count == 0)
		{
			return true;
		}
		BattleGroup battleGroup = target.model.BattleGroup;
		return _targetBattleGroup.ContainsKey(battleGroup);
	}

	private bool CheckTargetDefenseArea(BaseUnitCtrl target)
	{
		if (_targetDefenceArea.Count == 0)
		{
			return true;
		}
		DefenceArea defenceArea = target.model.DefenceArea;
		return _targetDefenceArea.ContainsKey(defenceArea);
	}

	private bool CheckTargetArmySoldier(BaseUnitCtrl target)
	{
		if (_targetArmySoldier.Count == 0)
		{
			return true;
		}
		ArmySoldier armySoldier = target.model.ArmySoldier;
		return _targetArmySoldier.ContainsKey(armySoldier);
	}

	private bool CheckTargetArmySpecify(BaseUnitCtrl target)
	{
		if (_targetArmySpecify.Count == 0)
		{
			return true;
		}
		ArmySpecify armySpecify = target.model.ArmySpecify;
		return _targetArmySpecify.ContainsKey(armySpecify);
	}

	private bool CheckTargetType(BaseUnitCtrl target)
	{
		UnitForces force;
		if (_grid != null)
		{
			BaseBuffDriver baseBuffDriver = _grid.BuffContainer.GetStatus(_buffId) as BaseBuffDriver;
			force = baseBuffDriver.AttackerForce;
		}
		else
		{
			force = _unit.model.unitForce;
		}
		if (_targetType == "0")
		{
			return target.model.IsEnemyForce(force);
		}
		if (_targetType == "1" && target.model.dynamicId == _unit.model.dynamicId)
		{
			return false;
		}
		if (_targetType == "1" || _targetType == "2")
		{
			return !target.model.IsEnemyForce(force);
		}
		return true;
	}

	private void OnHaloOwnerMove(PerformData performData, GridVector oldPos, GridVector newPos)
	{
		GetTargetsInHalo(oldPos);
		_tempTargetsInHalo.AddRange(_tempTargets);
		_tempTargets.Clear();
		List<BaseUnitCtrl> tempTargetsInHalo = _tempTargetsInHalo;
		GetTargetsInHalo(newPos);
		List<BaseUnitCtrl> tempTargets = _tempTargets;
		for (int i = 0; i < tempTargetsInHalo.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = tempTargetsInHalo.get_Item(i);
			if (!tempTargets.Contains(baseUnitCtrl))
			{
				ExcuteLeaveLogic(performData, baseUnitCtrl);
			}
		}
		for (int j = 0; j < tempTargets.Count; j++)
		{
			BaseUnitCtrl baseUnitCtrl2 = tempTargets.get_Item(j);
			if (!tempTargetsInHalo.Contains(baseUnitCtrl2))
			{
				ExcuteEnterLogic(performData, baseUnitCtrl2);
			}
		}
		_tempTargets.Clear();
		_tempTargetsInHalo.Clear();
	}

	private void OnHaloClear(PerformData performData)
	{
		GridVector pos = ((_grid != null) ? _grid.gridPos : _unit.model.pos);
		GetTargetsInHalo(pos);
		for (int i = 0; i < _tempTargets.Count; i++)
		{
			BaseUnitCtrl target = _tempTargets.get_Item(i);
			ExcuteLeaveLogic(performData, target);
		}
	}

	public override void Disable(PerformData performData)
	{
		OnHaloClear(performData);
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 3);
		_skillEventListener.RawRemoveListener(performData, 4);
		_skillEventListener.RawRemoveListener(performData, 8);
	}

	public override void Clear()
	{
		base.Clear();
		_tempTargets.Clear();
		_targetArmyType.Clear();
		_targetBattleGroup.Clear();
		if (_searchComponent != null)
		{
			_searchComponent.OnClear();
		}
		_tempTargets.Clear();
		_enterLogicDic.Clear();
		_leaveLogicDic.Clear();
		_hadSkillDriver = false;
		if (_enterSkillDriver != null)
		{
			_enterSkillDriver.Clear();
		}
		if (_leaveSkillDriver != null)
		{
			_leaveSkillDriver.Clear();
		}
	}

	public override void Pause(PerformData performData)
	{
		base.Pause(performData);
		OnHaloClear(performData);
		_skillEventListener.Pause(performData);
	}

	public override void Continue(PerformData performData)
	{
		base.Continue(performData);
		_skillEventListener.Continue(performData);
		GetTargetsInHalo(_unit.model.pos);
		for (int i = 0; i < _tempTargets.Count; i++)
		{
			BaseUnitCtrl target = _tempTargets.get_Item(i);
			ExcuteEnterLogic(performData, target);
		}
		_tempTargets.Clear();
	}
}
