using Lens.Framework;
using Protocal.Cs;

namespace Azur.Gameplay.WorldPlayable;

public class ExtraSyncContext : IClass
{
	public ExtContextType contextType;

	public int extraInt;

	public ulong extraLong;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		contextType = ExtContextType.EctQiboPuzzle;
		extraInt = 0;
		extraLong = 0uL;
	}
}
