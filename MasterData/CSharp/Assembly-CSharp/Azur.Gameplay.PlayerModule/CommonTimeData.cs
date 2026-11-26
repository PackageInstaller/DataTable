using Lens.Framework;

namespace Azur.Gameplay.PlayerModule;

public class CommonTimeData : IClass
{
	public int TimeId;

	public ulong StartTime;

	public ulong EndTime;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		TimeId = 0;
		StartTime = 0uL;
		EndTime = 0uL;
	}
}
