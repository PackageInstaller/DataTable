using Azur.Gameplay.CommonTimer;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableCommonTimerInitData : WorldCommonTimerInitData
{
	public bool customUIModule;

	public int belongPlayableId { get; set; }

	public override void OnReset()
	{
		base.OnReset();
		belongPlayableId = 0;
		customUIModule = false;
	}
}
