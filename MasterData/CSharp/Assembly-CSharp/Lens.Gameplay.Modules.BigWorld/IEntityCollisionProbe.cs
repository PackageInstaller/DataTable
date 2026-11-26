using Runtime.Collision;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IEntityCollisionProbe : ICollisionProbeTrigger, ICollisionTrigger, ICollisionProbe, ICollisionComponent
{
	EntityHandle entityHandle { get; }
}
