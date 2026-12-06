using System.ComponentModel;

public enum OFFINOLAEML
{
	[Description("随机生成")]
	Random = 1,
	[Description("最近生成")]
	Nearest,
	[Description("最远生成")]
	Furthest
}
