using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.UI;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableTimerUIOptions : UIModuleOptions
{
	public PlayableTimerCommand command;

	public EPlayTimerMode timerMode;

	public long totalTimeMS;

	public long warnTimeMS;

	public string tipLangKey;

	public long passedTimeMS;

	public bool visible;

	public override void OnReset()
	{
		base.OnReset();
		command = PlayableTimerCommand.None;
		timerMode = EPlayTimerMode.None;
		totalTimeMS = 0L;
		warnTimeMS = 0L;
		tipLangKey = null;
		passedTimeMS = 0L;
		visible = false;
	}
}
