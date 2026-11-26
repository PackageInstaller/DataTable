using System;
using Gameplay.Modules.BigWorld.Core.Enum;
using Runtime.Collision;

namespace Lens.Gameplay.Modules.BigWorld;

public struct ColliderTriggerAction : IEquatable<ColliderTriggerAction>
{
	public Action<ICollisionProbe> action;

	public ECollisionMask collisionMask;

	public EColliderTriggerType triggerType;

	public bool Equals(ColliderTriggerAction other)
	{
		if (object.Equals(action, other.action) && collisionMask == other.collisionMask)
		{
			return triggerType == other.triggerType;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is ColliderTriggerAction other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(action, (int)collisionMask, (int)triggerType);
	}
}
