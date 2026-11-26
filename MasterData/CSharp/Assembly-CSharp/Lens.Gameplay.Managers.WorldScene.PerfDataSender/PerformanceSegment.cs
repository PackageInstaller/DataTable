using System;

namespace Lens.Gameplay.Managers.WorldScene.PerfDataSender;

public class PerformanceSegment : IDisposable
{
	private PerformanceDataSender sender;

	private string previousName;

	public PerformanceSegment(PerformanceDataSender sender, string segmentName)
	{
		this.sender = sender;
		if (sender != null)
		{
			previousName = sender.currentSegmentName;
			sender.SetSegmentName(segmentName);
		}
	}

	public void Dispose()
	{
		if (sender != null)
		{
			sender.SetSegmentName(previousName);
		}
	}
}
