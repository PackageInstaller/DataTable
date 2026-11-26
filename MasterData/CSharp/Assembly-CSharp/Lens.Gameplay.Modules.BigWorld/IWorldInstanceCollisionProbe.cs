using Azur.Gameplay.Units.World;
using Runtime.Collision;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IWorldInstanceCollisionProbe : ICollisionProbeTrigger, ICollisionTrigger, ICollisionProbe, ICollisionComponent
{
	WorldInstance worldInstance { get; }
}
