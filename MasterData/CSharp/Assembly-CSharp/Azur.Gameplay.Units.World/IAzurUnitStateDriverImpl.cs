using Lens.Framework;

namespace Azur.Gameplay.Units.World;

public interface IAzurUnitStateDriverImpl : IClass
{
	void SetWorldUnit(WorldUnit unit);

	IAzurUnitStateBehavior GetBehaviorForStep(bool stateComplete, int stateStep);
}
