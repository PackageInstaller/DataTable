using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class CollisionDefinitionData
{
	public EColliderDefinitionType colliderDefinitionType;

	public EColliderDefinitionType Ignore;

	public EColliderDefinitionType FullyBlocked;

	public EColliderDefinitionType CanPush;
}
