using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class CellBuffElementEventArgs : BaseModuleEventArgs
{
	public int elementConfigId;

	public EElementType elementType;

	public int elementLayer;

	public override void OnReset()
	{
		elementConfigId = 0;
		elementType = EElementType.None;
		elementLayer = 0;
	}
}
