public class PlatformWorkStateInfo
{
	public long WorkNeedTime { get; private set; }

	public long WorkStartTime { get; private set; }

	public int WorkCount { get; private set; } = 1;

	public PlatformWorkStateInfo(long workNeedTime, long workStartTime, int workCount)
	{
		WorkNeedTime = workNeedTime;
		WorkStartTime = workStartTime;
		WorkCount = workCount;
	}

	public PlatformWorkState GetChildWorkState()
	{
		if (WorkStartTime == 0 && WorkNeedTime == 0)
		{
			return PlatformWorkState.Stop;
		}
		if (WorkStartTime == 0 && WorkNeedTime != 0)
		{
			return PlatformWorkState.Pause;
		}
		if (RpcClient.inst.ServerTime >= WorkStartTime + WorkNeedTime)
		{
			return PlatformWorkState.Finish;
		}
		return PlatformWorkState.Work;
	}
}
