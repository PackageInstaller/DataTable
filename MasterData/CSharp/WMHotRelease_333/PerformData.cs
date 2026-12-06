using System.Collections.Generic;

public class PerformData : BattleStateEventParam, IBattleDataClear
{
	public BaseUnitCtrl Attacker;

	public List<MapGridItemCtrl> Grids = new List<MapGridItemCtrl>();

	public List<BaseUnitCtrl> Targets = new List<BaseUnitCtrl>();

	public Dictionary<int, PreviewUnit> PreviewUnits = new Dictionary<int, PreviewUnit>();

	public bool CanAttackBack = true;

	public bool IsFirstStrike;

	private List<BattlePerformData> PerformList = new List<BattlePerformData>();

	public List<int> DeadTargets = new List<int>();

	public bool setNotActed;

	public bool IsWarning;

	public int PerformListCountBeforeWarning = -1;

	public BattleStateType ExtraAction { get; private set; }

	public BattleStateEventParam ExtraActionParam { get; private set; }

	public void AppendPerform(BattlePerformData data)
	{
		PerformList.Add(data);
	}

	public void AddWarinigPerformRecord()
	{
		IsWarning = true;
		if (PerformListCountBeforeWarning == -1)
		{
			PerformListCountBeforeWarning = PerformList.Count;
		}
	}

	public void InsertPerform(BattlePerformData data, int index)
	{
		PerformList.Insert(index, data);
	}

	public void AddDeadTargets(BaseUnitCtrl deadUnit)
	{
		int dynamicId = deadUnit.model.dynamicId;
		if (!DeadTargets.Contains(dynamicId))
		{
			DeadTargets.Add(dynamicId);
		}
	}

	public PreviewUnit TryAddPreviewUnit(BaseUnitCtrl unit)
	{
		if (!PreviewUnits.TryGetValue(unit.model.dynamicId, out var value))
		{
			value = BattleDataPool.Inst.GetBattleData<PreviewUnit>();
			value.Init(unit);
			PreviewUnits.Add(unit.model.dynamicId, value);
		}
		return value;
	}

	public PreviewUnit TryAddPreviewUnit(Dictionary<AttributeType, float> attriDic)
	{
		if (!PreviewUnits.TryGetValue(-1, out var value))
		{
			value = BattleDataPool.Inst.GetBattleData<PreviewUnit>();
			value.Init(attriDic);
			PreviewUnits.Add(-1, value);
		}
		return value;
	}

	public int GetPerformListCount()
	{
		return PerformList.Count;
	}

	public IReadOnlyList<BattlePerformData> GetPerformList()
	{
		return PerformList;
	}

	public void Cancel()
	{
		for (int num = PerformList.Count - 1; num >= 0; num--)
		{
			PerformList.get_Item(num).Undo();
		}
	}

	public void AddCheckPoint()
	{
		CheckPointData battleData = BattleDataPool.Inst.GetBattleData<CheckPointData>();
		AppendPerform(battleData);
	}

	public bool AddExtraAction(BattleStateType extraActionType, BattleStateEventParam extraActionParam)
	{
		if (ExtraAction == BattleStateType.ExtraActionPerformState)
		{
			return false;
		}
		ExtraAction = extraActionType;
		ExtraActionParam = extraActionParam;
		return true;
	}

	public void Clear()
	{
		Targets.Clear();
		Grids.Clear();
		Attacker = null;
		foreach (KeyValuePair<int, PreviewUnit> previewUnit in PreviewUnits)
		{
			BattleDataPool.Inst.ClearBattleData(previewUnit.Value);
		}
		PreviewUnits.Clear();
		ExtraAction = BattleStateType.NoneState;
		ExtraActionParam = null;
		for (int i = 0; i < PerformList.Count; i++)
		{
			BattleDataPool.Inst.ClearBattleData(PerformList.get_Item(i));
		}
		PerformList.Clear();
		DeadTargets.Clear();
		CanAttackBack = true;
		IsWarning = false;
		PerformListCountBeforeWarning = -1;
	}
}
