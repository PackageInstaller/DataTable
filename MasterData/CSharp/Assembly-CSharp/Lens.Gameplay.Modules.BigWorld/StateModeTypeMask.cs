using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum StateModeTypeMask : ulong
{
	None = 0uL,
	Hero3C = 2uL,
	HeroRide3CWaterSurface = 4uL,
	HeroRide3CGround = 8uL,
	HeroRide3CAir = 0x10uL,
	HeroRide3CGlide = 0x8000000uL,
	HeroRide3CHookAir = 0x80000000uL,
	Kibo3CWaterSurface = 0x20uL,
	Kibo3CGround = 0x40uL,
	Kibo3CAir = 0x80uL,
	KiboBattle3CWaterSurface = 0x100uL,
	KiboBattle3CGround = 0x200uL,
	KiboBattle3CAir = 0x400uL,
	Mount3CWaterSurface = 0x800uL,
	Mount3CGround = 0x1000uL,
	Mount3CAir = 0x2000uL,
	Mount3CHookAir = 0x100000000uL,
	Mount3CGlide = 0x10000000uL,
	NPC3C = 0x4000uL,
	HeroBeHit = 0x8000uL,
	KiboBeHitWaterSurface = 0x10000uL,
	KiboBeHitGround = 0x20000uL,
	KiboBeHitAir = 0x40000uL,
	HeroStroke = 0x80000uL,
	KiboStroke = 0x100000uL,
	HeroWorldInteraction = 0x200000uL,
	KiboWorldInteraction = 0x400000uL,
	MultiplayerCaress = 0x800000uL,
	Nestcoop = 0x1000000uL,
	HeroPhoto = 0x2000000uL,
	KiboPhoto = 0x4000000uL,
	HeroStory = 0x20000000uL,
	HeroPlay = 0x40000000uL,
	CoolRunning = 0x200000000uL,
	FlightChase = 0x400000000uL,
	HeroChairSitting = 0x800000000uL,
	HeroVehicleHook = 0x1000000000uL,
	HeroFlatSeat = 0x2000000000uL
}
