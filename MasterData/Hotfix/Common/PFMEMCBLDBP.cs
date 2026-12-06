using System.ComponentModel;

internal enum PFMEMCBLDBP
{
	All,
	[Description("相对于输入阵营的友军")]
	Ally,
	[Description("相对于输入阵营的敌对")]
	Enemy,
	[Description("只属于自己阵营")]
	OwnerStage
}
