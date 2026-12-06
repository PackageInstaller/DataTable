using System;
using System.ComponentModel;

[Flags]
public enum EBHEIOBDAML
{
	[Description("无")]
	None = 0,
	[Description("普通伤害")]
	Normal = 1,
	[Description("平摊伤害")]
	Spread = 2,
	[Description("偏转伤害")]
	Reflect = 4,
	[Description("拆分伤害(延迟伤害)")]
	Divide = 8
}
