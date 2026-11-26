using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum SkillLockStatus
{
	None = 0,
	LockDirection = 2,
	LockTarget = 4
}
