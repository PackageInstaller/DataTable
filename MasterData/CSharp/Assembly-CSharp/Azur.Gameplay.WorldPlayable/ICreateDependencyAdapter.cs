using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

internal interface ICreateDependencyAdapter
{
	PlayableObjectConfig OwnerConfig { get; }

	PlayableUnit OwnerUnit { get; }

	int OwnerObjectId { get; }

	void Activate(PlayableObjectCreateDependencyComponent component);

	void Deactivate();

	void Dispose();

	bool TrySubscribeDependency(int dependencyId);

	void ClearDependencySubscriptions();

	bool IsDependencyCreated(int dependencyId);

	bool TryGetDependencyConfig(int objectId, out PlayableObjectConfig objectConfig);

	bool IsOwnerInstanceCreatingOrCreated();

	void SetOwnerIgnoreAoi(bool ignore);

	void DestroyOwnerByDependency();

	void RecreateOwnerByDependency();
}
