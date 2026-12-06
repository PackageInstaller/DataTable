using System;
using System.ComponentModel;

[Flags]
public enum MBNEAAPCKOE
{
	Error = 0,
	[Description("敌方")]
	AOEEnemy = 1,
	[Description("除了自己以外的队友")]
	AOETeammate = 2,
	[Description("自己(检测范围)")]
	SelfInRange = 4,
	[Description("自己(不检测范围)")]
	SelfOutofRange = 8,
	[Description("选择的单位")]
	ChoosedTarget = 0x10,
	[Description("shape选定的所有格子")]
	ShapeGridsWithoutOccupy = 0x20,
	[Description("AOE范围内的掩体")]
	CoverInAOE = 0x40,
	[Description("非实体召唤物")]
	SummondNoEntity = 0x80,
	[Description("穿过的掩体")]
	CoverInThrough = 0x100,
	[Description("脚下覆盖的法术场")]
	CoverMagicField = 0x200,
	[Description("格子上的单位")]
	TargetOnGrid = 0x400,
	[Description("父结构")]
	MultiObject = 0x800,
	[Description("子结构")]
	BodyObject = 0x1000,
	[Description("敌方机关")]
	EnemyTrap = 0x2000,
	[Description("敌方(计算中心格)")]
	AOEEnemyCenterGrid = 0x4000,
	[Description("除了自己以外的队友(计算中心格)")]
	AOETeammateCenterGrid = 0x8000,
	[Description("友方机关")]
	AllyTrap = 0x10000,
	[Description("阻挡单位筛选")]
	BlockUnitFilter = 0x20000
}
