using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum ECollisionForceBehavior
{
	NoForceBehavior = 0,
	NotWalkable = 2,
	CanNotStepOn = 4
}
