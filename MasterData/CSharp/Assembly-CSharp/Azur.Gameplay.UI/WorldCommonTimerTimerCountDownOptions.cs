using Azur.Gameplay.PlayTimer;

namespace Azur.Gameplay.UI;

public class WorldCommonTimerTimerCountDownOptions : WorldCommonTimerUIOptions
{
	public long totalCountdownTime;

	public long warnTime;

	public override EPlayTimerMode timerMode => EPlayTimerMode.Timer_CountDown;

	public override void OnReset()
	{
		totalCountdownTime = 0L;
		warnTime = 0L;
		base.OnReset();
	}
}
