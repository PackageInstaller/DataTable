public class WaitPerformData : BattlePerformData
{
	public float wait = 1f;

	public WaitPerformData()
	{
		HadDuration = true;
	}

	public override void OnPerform()
	{
		WMTimer.Delay(wait, () =>
		{
			HadDuration = false;
		});
	}

	public static void Create(PerformData performData, float wait)
	{
		WaitPerformData battleData = BattleDataPool.Inst.GetBattleData<WaitPerformData>();
		battleData.wait = wait;
		performData.AppendPerform(battleData);
	}

	public override void Clear()
	{
		base.Clear();
		HadDuration = true;
	}
}
