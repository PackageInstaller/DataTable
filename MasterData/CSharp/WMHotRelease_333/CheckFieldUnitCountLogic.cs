using System.Collections.Generic;

public class CheckFieldUnitCountLogic : BaseSkillLogic
{
	private int _range = 1;

	private string _rangeType = "0";

	private string _targetType = "0";

	private int _checkCount;

	private string _compareType = "-1";

	private int _buffId = -1;

	private Dictionary<ArmyType, int> _targetArmyType = new Dictionary<ArmyType, int>();

	private Dictionary<BattleGroup, int> _targetBattleGroup = new Dictionary<BattleGroup, int>();

	private Dictionary<ArmySoldier, int> _targetArmySoldier = new Dictionary<ArmySoldier, int>();

	private Dictionary<ArmySpecify, int> _targetArmySpecify = new Dictionary<ArmySpecify, int>();

	private Dictionary<ArmyFamily, int> _targetArmyFamily = new Dictionary<ArmyFamily, int>();

	private SkillSearchUnitAroundPos _searchComponent;

	private List<BaseUnitCtrl> _tempTargets = new List<BaseUnitCtrl>();

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_rangeType = data.SkillParamDic.get_Item("range_type").ToString();
		_range = int.Parse(data.SkillParamDic.get_Item("range").ToString());
		_targetType = data.SkillParamDic.get_Item("target_type").ToString();
		_checkCount = int.Parse(data.SkillParamDic.get_Item("check_count").ToString());
		_compareType = data.SkillParamDic.get_Item("compare_type").ToString();
		if (data.SkillParamDic.ContainsKey("buff_id"))
		{
			_buffId = int.Parse(data.SkillParamDic.get_Item("buff_id").ToString());
		}
		if (data.SkillParamDic.ContainsKey("army_type"))
		{
			string[] array = data.SkillParamDic.get_Item("army_type").ToString().Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				_targetArmyType.Add((ArmyType)int.Parse(array[i]), 1);
			}
		}
		if (data.SkillParamDic.ContainsKey("army_soldier"))
		{
			string[] array2 = data.SkillParamDic.get_Item("army_soldier").ToString().Split(',');
			for (int j = 0; j < array2.Length; j++)
			{
				_targetArmySoldier.Add((ArmySoldier)int.Parse(array2[j]), 1);
			}
		}
		if (data.SkillParamDic.ContainsKey("army_specify"))
		{
			string[] array3 = data.SkillParamDic.get_Item("army_specify").ToString().Split(',');
			for (int k = 0; k < array3.Length; k++)
			{
				_targetArmySpecify.Add((ArmySpecify)int.Parse(array3[k]), 1);
			}
		}
		if (data.SkillParamDic.ContainsKey("battle_group"))
		{
			string[] array4 = data.SkillParamDic.get_Item("battle_group").ToString().Split(',');
			for (int l = 0; l < array4.Length; l++)
			{
				_targetBattleGroup.Add((BattleGroup)int.Parse(array4[l]), 1);
			}
		}
		if (data.SkillParamDic.ContainsKey("army_family"))
		{
			string[] array5 = data.SkillParamDic.get_Item("army_family").ToString().Split(',');
			for (int m = 0; m < array5.Length; m++)
			{
				_targetArmyFamily.Add((ArmyFamily)int.Parse(array5[m]), 1);
			}
		}
		if (_searchComponent == null && (_rangeType == "0" || _rangeType == "1"))
		{
			bool isManhattan = _rangeType != "0";
			_searchComponent = new SkillSearchUnitAroundPos(_range, isManhattan);
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		int num = 0;
		num = ((_grid == null) ? GetTargetsCount(_unit.model.pos) : GetTargetsCount(_grid.gridPos));
		if (Compare(num))
		{
			return PerformData.NextPerform[1];
		}
		return PerformData.NextPerform[0];
	}

	private int GetTargetsCount(GridVector pos)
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
			if (_grid != null && _grid.hasUnit)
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
		}
		else
		{
			List<BaseUnitCtrl> allAliveUnitCtrls = UnitManager.Inst.GetAllAliveUnitCtrls(-1, exceptBlock: true);
			for (int j = 0; j < allAliveUnitCtrls.Count; j++)
			{
				BaseUnitCtrl baseUnitCtrl = allAliveUnitCtrls.get_Item(j);
				if (CheckTargetValid(baseUnitCtrl))
				{
					_tempTargets.Add(baseUnitCtrl);
				}
			}
		}
		int count = _tempTargets.Count;
		_tempTargets.Clear();
		return count;
	}

	private bool Compare(int count)
	{
		if (_compareType == "-1")
		{
			return count < _checkCount;
		}
		if (_compareType == "-10")
		{
			return count <= _checkCount;
		}
		if (_compareType == "1")
		{
			return count > _checkCount;
		}
		if (_compareType == "10")
		{
			return count >= _checkCount;
		}
		return count == _checkCount;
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
		if (!CheckTargetArmyFamily(target))
		{
			return false;
		}
		return true;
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
		if (_targetType == "1" || _targetType == "2")
		{
			return !target.model.IsEnemyForce(force);
		}
		return true;
	}

	private bool CheckTargetArmyFamily(BaseUnitCtrl target)
	{
		if (_targetArmyFamily.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < target.model.ArmyFamilys.Count; i++)
		{
			ArmyFamily key = target.model.ArmyFamilys.get_Item(i);
			if (_targetArmyFamily.ContainsKey(key))
			{
				return true;
			}
		}
		return false;
	}

	public override void Clear()
	{
		base.Clear();
		if (_searchComponent != null)
		{
			_searchComponent.OnClear();
		}
	}
}
