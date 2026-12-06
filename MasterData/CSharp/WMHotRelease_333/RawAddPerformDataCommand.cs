public class RawAddPerformDataCommand : RawPerformCommand
{
	private BattlePerformData _performData;

	public static void CreateAndExcute(PerformData performData, BattlePerformData battlePerformData)
	{
		RawAddPerformDataCommand battleData = BattleDataPool.Inst.GetBattleData<RawAddPerformDataCommand>();
		battleData.Init(battlePerformData);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BattlePerformData performData)
	{
		_performData = performData;
	}

	public override void Clear()
	{
		base.Clear();
		_performData = null;
	}

	public override void PreExcute(PerformData performData)
	{
		performData.AppendPerform(_performData);
	}
}
