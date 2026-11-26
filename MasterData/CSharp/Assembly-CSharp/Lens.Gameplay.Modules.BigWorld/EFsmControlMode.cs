using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum EFsmControlMode
{
	BattleMode = 1,
	TankMode = 2,
	KiboCatchMode = BattleMode | TankMode
}
