using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoSummonReplace : ITransmitArgs, IClass
{
	public ulong srcGuid;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		srcGuid = 0uL;
	}
}
