public class RawTimeLineFinishCommand : RawPerformCommand
{
	private bool _needWaitFinish = true;

	private int _unitId = -1;

	public static void CreateAndExcute(PerformData performData, int unitId, bool needWaitFinish)
	{
		RawTimeLineFinishCommand battleData = BattleDataPool.Inst.GetBattleData<RawTimeLineFinishCommand>();
		battleData.Init(unitId, needWaitFinish);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(int unitId, bool needWaitFinish)
	{
		_needWaitFinish = needWaitFinish;
		_unitId = unitId;
	}

	public override void Clear()
	{
		base.Clear();
		_needWaitFinish = false;
		_unitId = -1;
	}

	public override void PreExcute(PerformData performData)
	{
		TimeLineFinishData battleData = BattleDataPool.Inst.GetBattleData<TimeLineFinishData>();
		battleData.DataType = PerformDataType.TimelineFinish;
		battleData.TimelineEvent = "allFinish";
		battleData.Init(_unitId, _needWaitFinish);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}
}
