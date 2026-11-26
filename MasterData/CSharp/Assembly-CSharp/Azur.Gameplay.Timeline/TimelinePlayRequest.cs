namespace Azur.Gameplay.Timeline;

public readonly struct TimelinePlayRequest(string state, string clip)
{
	public readonly string State = state;

	public readonly string Clip = clip;
}
