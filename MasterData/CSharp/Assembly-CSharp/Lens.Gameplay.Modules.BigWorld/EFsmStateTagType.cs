using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum EFsmStateTagType
{
	None = 0,
	Flying = 1,
	Swimming = 2,
	Jump = 4,
	Moving = 8,
	Mount = 0x10,
	Idle = 0x20,
	AllowIK = 0x40,
	KiboCatchAim = 0x80,
	CoolRunning = 0x100,
	CanKiboCatchAim = 0x200,
	ForceKiboCatchAim = 0x400,
	CanChangeMountInAir = 0x800
}
