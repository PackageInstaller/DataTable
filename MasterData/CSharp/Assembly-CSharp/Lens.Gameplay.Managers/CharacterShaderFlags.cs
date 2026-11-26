using System;

namespace Lens.Gameplay.Managers;

[Flags]
public enum CharacterShaderFlags
{
	None = 0,
	Character = 1,
	Weapon = 2,
	Transparent = 4,
	Expression = 8
}
