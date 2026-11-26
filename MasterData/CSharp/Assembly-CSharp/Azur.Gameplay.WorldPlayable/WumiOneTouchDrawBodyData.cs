using Lens.Framework;
using Unity.Mathematics;

namespace Azur.Gameplay.WorldPlayable;

public class WumiOneTouchDrawBodyData : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public int2 boardPos { get; internal set; }

	public int index { get; internal set; } = -1;

	public void OnReset()
	{
		boardPos = int2.zero;
		index = -1;
	}
}
