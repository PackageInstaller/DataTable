using System;
using System.ComponentModel;

[Flags]
public enum BHMCKNBAJIG
{
	[Description("强化效果")]
	Intensify = 1,
	[Description("弱化效果")]
	Weakening = 2,
	[Description("强化不可驱散")]
	IntensifyUndisposable = 4,
	[Description("弱化不可驱散")]
	WeakeningUndisposable = 8,
	[Description("中性特殊状态")]
	Neutrality = 0x10,
	[Description("控制效果")]
	ControlEffects = 0x20
}
