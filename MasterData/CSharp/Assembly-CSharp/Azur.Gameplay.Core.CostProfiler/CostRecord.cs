using Lens.Framework;

namespace Azur.Gameplay.Core.CostProfiler;

public class CostRecord : IClass
{
	public CostType mode;

	public string currentKey;

	public double startTime;

	public double endTime;

	public string remake;

	public string startMethod;

	public string endMethod;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
	}
}
