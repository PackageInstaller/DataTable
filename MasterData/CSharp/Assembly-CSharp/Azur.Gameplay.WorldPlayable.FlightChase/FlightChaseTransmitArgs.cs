using Gameplay.Tools.RailEditor;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldPlayable.FlightChase;

public class FlightChaseTransmitArgs : BaseTransmitArgs
{
	public RailConfig railConfig;

	public int railId;

	public int followEntityId;

	public override void OnReset()
	{
		railConfig = null;
		railId = -1;
		followEntityId = -1;
	}
}
