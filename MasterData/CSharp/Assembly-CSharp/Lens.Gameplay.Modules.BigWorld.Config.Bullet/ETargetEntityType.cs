using System;

namespace Lens.Gameplay.Modules.BigWorld.Config.Bullet;

[Flags]
public enum ETargetEntityType
{
	BattleType = 1,
	KiBoTower = 2,
	WorldItem = 4,
	WorldObstacle = 8,
	AirWall = 0x10,
	DetectTarget = 0x20,
	CanCatchTarget = 0x40,
	CanNotCatchTarget = 0x80
}
