using Lens.Framework;

namespace Lens.Gameplay.Scenario;

public class GrowUpStatus : IClass
{
	public int id;

	public int curCount;

	public int curDurationTime = -1;

	public int curEnableTime = -1;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		id = 0;
		curCount = 0;
		curDurationTime = -1;
		curEnableTime = -1;
	}
}
