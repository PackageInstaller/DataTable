using Azur.Gameplay.PlayTimer;

namespace Azur.Gameplay.UI;

public class WorldCommonTimerCountdownOptions : WorldCommonTimerUIOptions
{
	public long totalCountdownTime;

	public long warnTime;

	public string tipKey;

	public override EPlayTimerMode timerMode => EPlayTimerMode.CountDown;

	public override void OnReset()
	{
		totalCountdownTime = 0L;
		warnTime = 0L;
		tipKey = null;
		base.OnReset();
	}
}
