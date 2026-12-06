using System.ComponentModel;

public enum DKEKACDPGJM
{
	[Description("无效")]
	None,
	[Description("随机")]
	Random,
	[Description("距离")]
	Distance,
	[Description("属性")]
	Property,
	[Description("AOE方向排序, 按行或者列")]
	AOEDirection,
	[Description("是否存在Buff")]
	HasBuff,
	[Description("Buff层数")]
	BuffTier
}
