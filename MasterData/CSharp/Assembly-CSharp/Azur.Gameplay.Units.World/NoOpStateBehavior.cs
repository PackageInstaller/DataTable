using Lens.Framework;

namespace Azur.Gameplay.Units.World;

public class NoOpStateBehavior : IAzurUnitStateBehavior, IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
	}

	public void OnEnterState()
	{
	}

	public void OnUpdateState(float deltaTime)
	{
	}

	public void OnExitState()
	{
	}
}
