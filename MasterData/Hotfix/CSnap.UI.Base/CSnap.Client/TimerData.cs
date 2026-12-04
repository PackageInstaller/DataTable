namespace CSnap.Client;

internal class TimerData : ITimerData
{
	public TimerManager.TimerHandler callback;

	public int repeat;

	public TimerData()
	{
		type = ETimerType.Normal;
	}
}
