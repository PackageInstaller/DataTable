namespace Gameplay.World.MonoUpdateHostManager;

public interface IManualUpdate
{
	string ClassName { get; }

	int ClassNameHash { get; }

	bool IsUpdateOnce { get; }

	bool ForceUpdateEveryFrame { get; }

	bool IsNeedUpdate { get; set; }

	int CheckDirtyInterval { get; }

	int UpdateInterval { get; }

	int ManagedIndex { get; set; }

	bool CheckDirty();

	void ManualUpdate();
}
