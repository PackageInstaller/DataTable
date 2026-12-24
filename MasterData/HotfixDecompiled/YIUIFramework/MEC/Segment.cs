namespace MEC
{
	public enum Segment
	{
		Invalid = -1,
		Update,
		LateUpdate,
		SlowUpdate,
		RealtimeUpdate,
		EndOfFrame,
		FixedUpdate,
		LateFixedUpdate,
		ManualTimeframe
	}
}
