using System;
using System.ComponentModel;

[Flags]
public enum ALJEPNLAPPC
{
	[Description("忽视防御")]
	ShieldResist = 1,
	[Description("忽视抵抗")]
	HitDamageResist = 2,
	[Description("忽略元素抵抗")]
	ElementResist = 4,
	[Description("忽略增伤")]
	DamageInc = 8,
	[Description("忽略元素增伤")]
	ElementInc = 0x10
}
