using System;

namespace Lens.Gameplay.Story;

[Serializable]
public class SubtitleData
{
	public enum SubtitleDataStatus
	{
		UnStart,
		Playing,
		Finished
	}

	public int id;

	public double startTime;

	public double endTime;

	[NonSerialized]
	public SubtitleDataStatus status;
}
