using System;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Flags]
public enum PartyStateFlags
{
	None = 0,
	Bubble = 2,
	Blot = 4,
	Hiding = 8,
	ChargeHenShin = 0x10,
	Shield = 0x20,
	Accelerate = 0x40,
	ThornHenShin = 0x80,
	Decelerate = 0x100,
	DizzinessHenShin = 0x200,
	Dizziness = 0x400,
	SteppingOnBanana = 0x800,
	WindSite = 0x1000,
	Bow = 0x8000
}
