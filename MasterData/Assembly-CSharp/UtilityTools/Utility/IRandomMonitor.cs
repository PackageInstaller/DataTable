using System;

namespace UtilityTools.Utility;

public interface IRandomMonitor : IDisposable
{
	bool IsTrigger();

	void Destroy();
}
