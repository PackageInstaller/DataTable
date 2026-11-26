using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.AreaTriggerBuff;

public class AreaTriggerBuffRemoveTargetEntityArgs : IClass, ITransmitArgs
{
	public int TargetEntityId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		TargetEntityId = 0;
	}
}
