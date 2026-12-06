public class RawTriggerCommand : RawPerformCommand
{
	private int _id = -1;

	private int _index = -1;

	private bool _finishOnTrigger;

	private TriggerFrom _from;

	private BaseUnitCtrl _unit;

	private MapGridItemCtrl _grid;

	private TriggerParam _param;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl unit, TriggerFrom from, int id, int index, TriggerParam param, bool finishOnTrigger)
	{
		RawTriggerCommand battleData = BattleDataPool.Inst.GetBattleData<RawTriggerCommand>();
		battleData.Init(unit, from, id, index, param, finishOnTrigger);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	public static void CreateAndExcuteForGrid(PerformData performData, MapGridItemCtrl grid, TriggerFrom from, int id, int index, TriggerParam param, bool finishOnTrigger)
	{
		RawTriggerCommand battleData = BattleDataPool.Inst.GetBattleData<RawTriggerCommand>();
		battleData.Init(grid, from, id, index, param, finishOnTrigger);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl unit, TriggerFrom from, int id, int index, TriggerParam param, bool finishOnTrigger)
	{
		Init(unit, null, from, id, index, param, finishOnTrigger);
	}

	private void Init(MapGridItemCtrl grid, TriggerFrom from, int id, int index, TriggerParam param, bool finishOnTrigger)
	{
		Init(null, grid, from, id, index, param, finishOnTrigger);
	}

	private void Init(BaseUnitCtrl unit, MapGridItemCtrl grid, TriggerFrom from, int id, int index, TriggerParam param, bool finishOnTrigger)
	{
		if (HotApp.inst.IsEditor && unit != null)
		{
			EditorDebug.Log(unit.model.NumberBasic, ";", from, ";", id, ";", index);
		}
		_unit = unit;
		_grid = grid;
		_from = from;
		_id = id;
		_index = index;
		_param = param;
		_finishOnTrigger = finishOnTrigger;
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_grid = null;
		_from = TriggerFrom.None;
		_id = -1;
		_param = null;
		_finishOnTrigger = false;
	}

	public override void PreExcute(PerformData performData)
	{
		TriggerData battleData = BattleDataPool.Inst.GetBattleData<TriggerData>();
		battleData.Init(_unit, _grid, _from, _id, _index, _param);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		if (_finishOnTrigger && _from == TriggerFrom.Buff)
		{
			RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _id);
		}
	}
}
