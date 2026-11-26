using System;

namespace Lens.Gameplay.Managers;

[Flags]
public enum EConflictStrategy
{
	Coexist = 1,
	Exclusive = 2
}
