using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

internal sealed class AnimatorTimelineSharedAudioGroupState
{
	public readonly HashSet<object> members = new HashSet<object>();

	public bool hasGroupCdPlayTime;

	public float groupCdPlayTime;

	public bool hasEnterCdPlayTime;

	public float enterCdPlayTime;

	public bool hasExitCdPlayTime;

	public float exitCdPlayTime;

	public int groupCount;
}
