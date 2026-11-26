using System;

namespace AzurEngine.Streamix.Core;

public class InstanceHub
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("InstanceHub");

	public int InstanceCapacity { get; private set; }

	public int EntryCapacity { get; private set; }

	public InstanceHub(int capacity)
	{
		InstanceCapacity = capacity;
		EntryCapacity = capacity;
	}

	public void EnsureInstanceCapacity(int requiredCapacity)
	{
		if (requiredCapacity > InstanceCapacity)
		{
			int num = Math.Max(InstanceCapacity * 2, requiredCapacity);
			sLog.Info("[InstanceHub] EnsureInstanceCapacity: {0} → {1}", InstanceCapacity, num);
			InstanceCapacity = num;
		}
	}

	public void EnsureEntryCapacity(int requiredCapacity)
	{
		if (requiredCapacity > EntryCapacity)
		{
			int num = Math.Max(EntryCapacity * 2, requiredCapacity);
			sLog.Info("[InstanceHub] EnsureEntryCapacity: {0} → {1}", EntryCapacity, num);
			EntryCapacity = num;
		}
	}

	public void Dispose()
	{
		sLog.Info("[InstanceHub] Disposing...");
		InstanceCapacity = 0;
		EntryCapacity = 0;
	}
}
