namespace CSnap.Client;

internal abstract class ITimerData
{
	public ETimerType type;

	public uint timerId;

	public float intervalTime;

	public float nextTriggerTime;

	public bool isRemoved;
}
