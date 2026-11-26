using Lens.Framework;

namespace Azur.Gameplay.World.Service;

public class EntityThreatInfo : IClass
{
	public ulong uuid { get; set; }

	public uint threatValue { get; set; }

	public uint attackTimeValue { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		uuid = 0uL;
		threatValue = 0u;
		attackTimeValue = 0u;
	}
}
