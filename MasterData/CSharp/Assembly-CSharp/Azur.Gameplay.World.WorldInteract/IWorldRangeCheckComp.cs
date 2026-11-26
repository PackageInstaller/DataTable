namespace Azur.Gameplay.World.WorldInteract;

public interface IWorldRangeCheckComp
{
	void InitRange(float range);

	bool IsInRange(float distance);
}
