using Gameplay.Tools.RailEditor;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldPlayable.TeleportGate;

public class TeleportGateTransmitArgs : BaseTransmitArgs
{
	public RailConfig railConfig;

	public int railId;

	public override void OnReset()
	{
		railConfig = null;
		railId = -1;
	}
}
