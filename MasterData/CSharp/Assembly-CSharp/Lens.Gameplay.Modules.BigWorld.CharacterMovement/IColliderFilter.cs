using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

public interface IColliderFilter
{
	bool Filter(Collider otherCollider);
}
