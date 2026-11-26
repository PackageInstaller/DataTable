using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoSummonRemoveRobotArgs : ITransmitArgs, IClass
{
	public int petId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
	}
}
