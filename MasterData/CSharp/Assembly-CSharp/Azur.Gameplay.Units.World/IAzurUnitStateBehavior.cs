using Lens.Framework;

namespace Azur.Gameplay.Units.World;

public interface IAzurUnitStateBehavior : IClass
{
	void OnEnterState();

	void OnUpdateState(float deltaTime);

	void OnExitState();
}
