using System;
using System.ComponentModel;

[Flags]
public enum HLPFMODOINK
{
	Error = 0,
	[Description("敌方")]
	Enemy = 1,
	[Description("除了自己以外的队友")]
	Teammate = 2,
	[Description("自己")]
	Self = 4,
	[Description("召唤物")]
	Summoned = 8,
	[Description("空的格子")]
	GroundEmpty = 0x10,
	[Description("占用的格子")]
	GroundOccupied = 0x20,
	[Description("十字方向")]
	CrossDirection = 0x40,
	[Description("已经行动的角色")]
	OperatedRole = 0x80,
	[Description("父结构")]
	MultiObject = 0x800,
	[Description("子结构")]
	BodyObject = 0x1000,
	[Description("机关")]
	Trap = 0x2000,
	[Description("法术场地格")]
	Cell = 0x4000,
	[Description("自己召唤的召唤物和镜像")]
	SummonOrMirageBySelf = 0x8000,
	[Description("不能包括召唤物和镜像的敌方单位")]
	EnemyNotSummon = 0x10000,
	[Description("替换为子目标")]
	Replace2SubTarget = 0x20000,
	[Description("友方可上车单位")]
	AllyUnitCanBoard = 0x40000
}
