using System;

namespace Azur.Gameplay.Units.World;

public class ScanEventComponent : AzurUnitComponent
{
	public bool IsScanned { get; private set; }

	public event Action<int> Scanned;

	public void MarkScanned()
	{
		IsScanned = true;
	}

	public void NotifyScanned(int entityId)
	{
		MarkScanned();
		Scanned?.Invoke(entityId);
	}

	protected override void OnCreate()
	{
		IsScanned = false;
	}

	protected override void OnDispose()
	{
		IsScanned = false;
		Scanned = null;
	}
}
