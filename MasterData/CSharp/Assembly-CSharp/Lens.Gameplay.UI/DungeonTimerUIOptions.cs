using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public abstract class DungeonTimerUIOptions : UIModuleOptions
{
	public abstract EPlayTimerMode timerMode { get; }
}
