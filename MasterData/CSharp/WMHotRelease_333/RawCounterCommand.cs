public class RawCounterCommand : RawPerformCommand
{
	private int _number = -1;

	private int _id = -1;

	private bool _finishOnCount0;

	private TriggerFrom _from;

	private BaseUnitCtrl _unit;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl unit, int number, TriggerFrom from, int id, bool finishOnCount0)
	{
		RawCounterCommand battleData = BattleDataPool.Inst.GetBattleData<RawCounterCommand>();
		battleData.Init(unit, number, from, id, finishOnCount0);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl unit, int number, TriggerFrom from, int id, bool finishOnCount0)
	{
		_unit = unit;
		_number = number;
		_from = from;
		_id = id;
		_finishOnCount0 = finishOnCount0;
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_number = -1;
		_from = TriggerFrom.None;
		_id = -1;
		_finishOnCount0 = false;
	}

	public override void PreExcute(PerformData performData)
	{
		CounterData battleData = BattleDataPool.Inst.GetBattleData<CounterData>();
		battleData.Init(_unit, _number, _from, _id);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		if (_finishOnCount0 && _from == TriggerFrom.Buff)
		{
			ICounter counter = battleData.GetCounter();
			if (counter.CurrentCount() == 0)
			{
				RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _id);
			}
		}
	}
}
