using Azur.Gameplay.PlayTimer;

namespace Azur.Gameplay.UI;

public class WorldCommonTimerNormalOptions : WorldCommonTimerUIOptions
{
	public new EPlayTimerMode mode = EPlayTimerMode.Normal;

	public long totalCountdownTime;

	public override EPlayTimerMode timerMode => mode;

	public override void OnReset()
	{
		mode = EPlayTimerMode.Normal;
		totalCountdownTime = 0L;
		base.OnReset();
	}
}
