namespace Lens.Gameplay.Modules.BigWorld;

public interface IBulletLogicObject
{
	bool canTrigger { get; }

	bool CheckTarget(EntityHandle target, BulletHitResult bulletHitResult);
}
