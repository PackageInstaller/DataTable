public class RawOnlyPerformCommand : RawPerformCommand
{
	private bool _needInterceptPerform;

	private string _timelineName = string.Empty;

	private BaseUnitCtrl _actor;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl actor, string timelineName, bool needInterceptPerform)
	{
		RawOnlyPerformCommand battleData = BattleDataPool.Inst.GetBattleData<RawOnlyPerformCommand>();
		battleData.Init(actor, timelineName, needInterceptPerform);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl actor, string timelineName, bool needInterceptPerform)
	{
		_actor = actor;
		_timelineName = timelineName;
		_needInterceptPerform = needInterceptPerform;
	}

	public override void Clear()
	{
		base.Clear();
		_timelineName = string.Empty;
		_actor = null;
		_needInterceptPerform = false;
	}

	public override void PreExcute(PerformData performData)
	{
		PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(performData, _actor, null, _timelineName, DamageType.None);
		playTimeLineData.NeedWaitFinish = false;
	}
}
