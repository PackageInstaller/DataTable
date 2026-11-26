using System;

namespace Azur.Gameplay.PhysicsSimulation;

[Obsolete("使用CollisionDispatch代替")]
[Flags]
public enum EDetectorType : uint
{
	None = 0u,
	Hero = 1u,
	Npc = 2u,
	Monster = 4u,
	PuzzleItem = 8u,
	Pet = 0x10u,
	MoveVehicleItem = 0x20u,
	All = Hero | Npc | Monster | PuzzleItem | Pet | MoveVehicleItem
}
