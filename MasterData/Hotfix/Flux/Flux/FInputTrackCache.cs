namespace Flux;

public class FInputTrackCache : FTrackCache
{
	public FInputTrackCache(FInputTrack track)
		: base(track)
	{
	}

	protected override bool BuildInternal()
	{
		return true;
	}

	protected override bool ClearInternal()
	{
		return true;
	}

	public override void GetPlaybackAt(float sequenceTime)
	{
		Track.UpdateEventsEditor((int)(sequenceTime * (float)Track.Sequence.FrameRate), sequenceTime);
	}
}
