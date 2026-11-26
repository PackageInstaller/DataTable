using System;

namespace Lens.Gameplay.Managers.WorldScene.PerfDataSender;

public class PerformanceSegmentOptimized : IDisposable
{
	private PerformanceDataSenderOptimized sender;

	private string previousName;

	public PerformanceSegmentOptimized(PerformanceDataSenderOptimized sender, string segmentName)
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
