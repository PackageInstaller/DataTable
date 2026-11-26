using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellRogueCheckArgs : BaseModuleEventArgs
{
	public int dragonId;

	public override void OnReset()
	{
		dragonId = 0;
	}
}
