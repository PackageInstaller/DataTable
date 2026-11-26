using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellHeroAvatarEventArgs : BaseModuleEventArgs
{
	public ulong heroId;

	public override void OnReset()
	{
		heroId = 0uL;
	}
}
