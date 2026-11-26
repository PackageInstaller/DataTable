using Lens.Framework;

namespace Azur.Gameplay.Units.World;

public class DefaultAzurUnitStateDriverImpl : IAzurUnitStateDriverImpl, IClass
{
	public static readonly DefaultAzurUnitStateDriverImpl Instance = new DefaultAzurUnitStateDriverImpl();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
	}

	public void SetWorldUnit(WorldUnit unit)
	{
	}

	public IAzurUnitStateBehavior GetBehaviorForStep(bool stateComplete, int stateStep)
	{
		return ClassManager.Get<NoOpStateBehavior>();
	}
}
