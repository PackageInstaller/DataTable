using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class AccessoryEventArgs : BaseModuleEventArgs
{
	public int index;

	public override void OnReset()
	{
		index = 0;
	}
}
