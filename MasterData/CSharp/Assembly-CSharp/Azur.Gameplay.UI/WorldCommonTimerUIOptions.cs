using Azur.Gameplay.PlayTimer;

namespace Azur.Gameplay.UI;

public abstract class WorldCommonTimerUIOptions : UIModuleOptions
{
	public abstract EPlayTimerMode timerMode { get; }
}
