namespace Azur.Gameplay.PlayTimer;

public static class PlayTimerModeExtensions
{
	public static bool IsCountDown(this EPlayTimerMode mode)
	{
		if (mode != EPlayTimerMode.CountDown && mode != EPlayTimerMode.Timer_CountDown && mode != EPlayTimerMode.Normal_CountDown)
		{
			return mode == EPlayTimerMode.CountDownRealistic;
		}
		return true;
	}
}
