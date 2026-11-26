using Azur.Gameplay.Units.World;

namespace Azur.Gameplay.Units;

public interface IWorldUnitLateUpdate
{
	bool LateUpdateRegistered { get; }

	void OnLateUpdate(float deltaTime);

	void RegisterLateUpdateComponent(IUnitComponentLateUpdate component);

	void DeregisterLateUpdateComponent(IUnitComponentLateUpdate component);
}
