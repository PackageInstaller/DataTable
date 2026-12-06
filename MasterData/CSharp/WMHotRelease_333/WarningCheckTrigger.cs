using System.Collections.Generic;

public class WarningCheckTrigger : BaseTrigger
{
	private List<GridVector> _rangeOffset;

	private List<GridVector> _warningPos = new List<GridVector>();

	private GridRangeType _gridRangeType;

	private int _range;

	private Dictionary<GridFilterType, List<string>> _rangeGridsFilter = new Dictionary<GridFilterType, List<string>>();

	private Dictionary<ArmyType, int> _targetArmyType = new Dictionary<ArmyType, int>();

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic.ContainsKey("target_army_type"))
		{
			string[] array = data.SkillParamDic.get_Item("target_army_type").ToString().Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				_targetArmyType.Add((ArmyType)int.Parse(array[i]), 1);
			}
		}
		else
		{
			_targetArmyType.Add(ArmyType.Land, 1);
		}
		string rangeGridsStr = data.SkillParamDic.get_Item("range_grids").ToString();
		CalcRangeOffset(rangeGridsStr);
		InitEventListenerInfo(45, OnWarningCheck, this);
	}

	private void CalcRangeOffset(string rangeGridsStr)
	{
		string[] array = rangeGridsStr.Split(';');
		try
		{
			_gridRangeType = (GridRangeType)int.Parse(array[0]);
		}
		catch
		{
			_gridRangeType = GridRangeType.Manhattan;
		}
		if (_gridRangeType != GridRangeType.AttackRange && _gridRangeType != GridRangeType.WalkRange)
		{
			_rangeOffset = MapGridRange.CalcRange(rangeGridsStr);
		}
		if (_gridRangeType == GridRangeType.Manhattan || _gridRangeType == GridRangeType.Sudoku)
		{
			_range = int.Parse(array[1]);
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		base.Excute(data, inputData);
		SkillIndicatorData skillRange = SkillIndicator.GetSkillRange(_unit.model, _unit.model.pos, PerformData.SkillType, MapGridType.Skill, _gridRangeType, _rangeGridsFilter, _rangeOffset);
		List<GridVector> redPos = skillRange.GetRedPos(_unit.model.pos);
		_warningPos.Clear();
		_warningPos.AddRange(redPos);
		AddEventListener(data, 45);
		return PerformData.NextPerform[0];
	}

	private void OnWarningCheck(int id, IParam param)
	{
		AttackWarningCheckParam attackWarningCheckParam = param as AttackWarningCheckParam;
		if (attackWarningCheckParam.Target.model.dynamicId != _unit.model.dynamicId && _unit.model.IsEnemyForce(attackWarningCheckParam.Target.model) && CheckTargetArmyType(attackWarningCheckParam.Target) && CheckPosInWarningField(attackWarningCheckParam.Target, _warningPos) && _skillDriver != null)
		{
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Attacker = _unit;
			battleData.Target = attackWarningCheckParam.Target;
			_skillDriver.DriverExcute(attackWarningCheckParam.PerformData, battleData);
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	private bool CheckTargetArmyType(BaseUnitCtrl target)
	{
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

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		RemoveEventListener(performData, 45);
	}

	public override void Clear()
	{
		base.Clear();
		_rangeOffset = null;
		_warningPos.Clear();
		_gridRangeType = GridRangeType.AttackRange;
		_rangeGridsFilter.Clear();
		_targetArmyType.Clear();
	}

	public void ChangeRange(int changeRange)
	{
		if (_gridRangeType == GridRangeType.Manhattan || _gridRangeType == GridRangeType.Sudoku)
		{
			int num = _range + changeRange;
			string str = (int)_gridRangeType + ";" + num;
			_rangeOffset = MapGridRange.CalcRange(str);
		}
	}

	public static bool CheckPosInWarningField(BaseUnitCtrl target, List<GridVector> warningPos)
	{
		List<GridVector> curOccupyGrids = target.model.curOccupyGrids;
		return warningPos.HasIntersection(curOccupyGrids);
	}
}
