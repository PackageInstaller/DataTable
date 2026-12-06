using System;
using System.ComponentModel;

[Flags]
public enum OJPIHLKEBKA
{
	[Description("改变前")]
	BeforeChange = 1,
	[Description("改变后")]
	AfterChange = 2,
	[Description("销毁后")]
	AfterDestroy = 4,
	[Description("延迟销毁")]
	DelayDestroy = 8
}
