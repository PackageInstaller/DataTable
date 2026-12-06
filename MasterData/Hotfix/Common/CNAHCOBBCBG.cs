using System;
using System.ComponentModel;

[Flags]
public enum CNAHCOBBCBG
{
	[Description("无任何效果")]
	None = 0,
	[Description("烟雾地格")]
	Fog = 1,
	[Description("烟雾地格失效")]
	FogInvalid = 2
}
