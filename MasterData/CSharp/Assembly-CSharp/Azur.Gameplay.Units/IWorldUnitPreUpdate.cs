using Azur.Gameplay.Units.World;

namespace Azur.Gameplay.Units;

public interface IWorldUnitPreUpdate
{
	bool PreUpdateRegistered { get; }

	void OnPreUpdate(float deltaTime);

	void RegisterPreUpdateComponent(IUnitComponentPreUpdate component);

	void DeregisterPreUpdateComponent(IUnitComponentPreUpdate component);
}
