using System;

namespace AzurEngine.Streaming.BRG.WP;

internal class CellRuntimeState : IDisposable
{
	public CellBrgRuntimeData BakeData;

	public bool Activated;

	public CellLodResidency Residency;

	public bool PendingDirtyRelease;

	public void Dispose()
	{
		Residency?.Dispose();
		Residency = null;
	}
}
