namespace Azur.Gameplay.Units.World;

public readonly struct UpdateContext(float deltaTime, float rawDeltaTime)
{
	public readonly float deltaTime = deltaTime;

	public readonly float rawDeltaTime = rawDeltaTime;
}
