using UnityEngine.Playables;

namespace Azur.Gameplay.Timeline;

public struct TimelineDebugSnapshot
{
	public string DisplayName;

	public string CurrentStateName;

	public string CurrentClipName;

	public bool IsTransition;

	public double DirectorTime;

	public double DirectorDuration;

	public PlayState DirectorPlayState;

	public bool IsValid;

	public string PreviousStateName;

	public string TimelineResourcePath;
}
