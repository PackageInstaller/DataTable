using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoArenaSummonRangeEffectArgs : ITransmitArgs, IClass
{
	public bool isGlobal;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		isGlobal = false;
	}
}
