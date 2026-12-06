using System.ComponentModel;

internal enum IAKPLOAHBEL
{
	DoNotUse_Start = 10001,
	[Description("战斗预部署前")]
	BattleCoreStageInto,
	[Description("当Thread开始")]
	BattleCoreThreadStart,
	[Description("当Thread停止")]
	BattleCoreThreadStop,
	[Description("当Thread异常")]
	BattleCoreThreadPanic,
	[Description("Command空闲")]
	CommandManagerIdle
}
