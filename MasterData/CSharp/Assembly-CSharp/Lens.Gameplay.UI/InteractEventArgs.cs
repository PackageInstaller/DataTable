using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class InteractEventArgs : BaseModuleEventArgs
{
	public int index;

	public override void OnReset()
	{
		index = 0;
	}
}
