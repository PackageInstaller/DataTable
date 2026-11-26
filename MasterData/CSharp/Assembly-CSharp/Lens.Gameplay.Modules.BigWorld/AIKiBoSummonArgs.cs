using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class AIKiBoSummonArgs : ITransmitArgs, IClass
{
	public int cardIndex;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
	}
}
