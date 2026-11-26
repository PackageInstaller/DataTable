using Azur.Gameplay.PlayTimer;

namespace Lens.Gameplay.UI;

public class DungeonTimerCountdownOption : DungeonTimerUIOptions
{
	public long totalCountdownTime;

	public long warnTime;

	public string tipKey;

	public string warnSfx;

	public override EPlayTimerMode timerMode => EPlayTimerMode.CountDown;

	public override void OnReset()
	{
		totalCountdownTime = 0L;
		warnTime = 0L;
		tipKey = null;
		warnSfx = null;
		base.OnReset();
	}
}
