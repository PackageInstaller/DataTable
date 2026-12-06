using System.ComponentModel;

public enum AEMDELADLHF
{
	[Description("物理")]
	Physic = 0,
	[Description("燃烧")]
	Fire = 1,
	[Description("电导")]
	Electric = 2,
	[Description("冷凝")]
	Ice = 4,
	[Description("酸蚀")]
	Poison = 8,
	[Description("浊刻")]
	Water = 0x10,
	[Description("重势")]
	Soil = 0x20,
	[Description("寄生")]
	Grass = 0x40
}
