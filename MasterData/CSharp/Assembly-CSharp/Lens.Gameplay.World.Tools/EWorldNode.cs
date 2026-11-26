using System;

namespace Lens.Gameplay.World.Tools;

[Flags]
public enum EWorldNode
{
	NavMesh = 1,
	Camera = 2,
	Npc = 4,
	Item = 8,
	Tag = 0x10,
	BattleArea = 0x20,
	Area = 0x40,
	PhysicsVolume = 0x80,
	CurvySpline = 0x100,
	PosPath = 0x200,
	CommonPoint = 0x400,
	WorldData = 0x800,
	Enemy = 0x1000,
	Other = 0x2000,
	EnemyGroup = 0x4000,
	Playable = 0x8000,
	Path = 0x10000,
	STP = 0x20000,
	RandomEvent = 0x40000,
	DynamicGroup = 0x100000,
	EMP = 0x200000,
	EEP = 0x400000,
	AreaCheck = 0x800000,
	NavmeshBakeHide = Camera | Npc | Item | Tag | BattleArea | Area | PhysicsVolume | CurvySpline | PosPath | CommonPoint
}
