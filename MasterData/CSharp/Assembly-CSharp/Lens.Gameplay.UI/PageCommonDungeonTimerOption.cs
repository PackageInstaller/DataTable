using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageCommonDungeonTimerOption : UIOptions
{
	public DungeonTimerUIOptions moduleOption;

	public override void OnReset()
	{
		base.OnReset();
		moduleOption = null;
	}
}
