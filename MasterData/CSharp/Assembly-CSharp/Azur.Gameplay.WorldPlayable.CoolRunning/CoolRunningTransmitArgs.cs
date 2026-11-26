using Gameplay.Tools.RailEditor;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.CoolRunning;

public class CoolRunningTransmitArgs : BaseTransmitArgs
{
	public Transform coolRunningRelateTransform;

	public RailConfig railConfig;

	public int railId;

	public int followEntityId;

	public override void OnReset()
	{
		coolRunningRelateTransform = null;
		railConfig = null;
		railId = -1;
		followEntityId = -1;
	}
}
