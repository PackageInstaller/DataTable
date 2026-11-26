using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum FindPointCheckType
{
	None = 0,
	CheckGround = 1,
	CheckSpatial = 2,
	CheckConnectivity = 4,
	CheckHeightDifference = 8,
	CheckNavigatePath = 0x10,
	CheckAirWall = 0x20,
	CheckWaterSurface = 0x40,
	CheckAir = 0x80
}
