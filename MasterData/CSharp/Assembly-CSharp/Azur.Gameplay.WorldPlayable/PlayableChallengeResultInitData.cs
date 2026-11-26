using Azur.Gameplay.ChallengeStart;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableChallengeResultInitData : WorldChallengeStartInitData
{
	public int belongPlayableId { get; set; }

	public bool customUIModule { get; set; }

	public override void OnReset()
	{
		base.OnReset();
		belongPlayableId = 0;
		customUIModule = false;
	}
}
