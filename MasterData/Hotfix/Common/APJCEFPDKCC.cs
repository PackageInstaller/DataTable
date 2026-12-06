using System.ComponentModel;

public enum APJCEFPDKCC
{
	[Description("None")]
	None,
	[Description("稳态崩溃时,才能存在")]
	ExistSuppressed,
	[Description("被免疫")]
	Immunity,
	[Description("非同组最大等级")]
	NotMaxLayer,
	[Description("同组buff等级,已达上限")]
	ReachGroupLimit,
	[Description("层数或lifetime为0")]
	LayerOrLifeTimeIsNone,
	[Description("已存在护盾类型2的Buff")]
	ExistBuffShieldType,
	[Description("Supprot单位只接受Maker是自己的buff")]
	SupportOnly,
	[Description("免疫法术场的buff")]
	ImmunityCellBuff
}
