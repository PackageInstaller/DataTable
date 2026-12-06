using System.ComponentModel;

public enum FJFOIMPDCML
{
	[Description("轻型弹")]
	Light = 2,
	[Description("中型弹")]
	Middle = 4,
	[Description("重型弹")]
	Heavy = 8,
	[Description("近战")]
	Melee = 0x10,
	[Description("霰弹")]
	Shot = 0x20
}
