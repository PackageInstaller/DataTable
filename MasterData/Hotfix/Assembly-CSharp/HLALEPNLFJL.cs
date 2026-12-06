using System.ComponentModel;

public enum HLALEPNLFJL
{
	[Description("准备预热阶段，异步运行，会准备下次预算")]
	Ready2Prewarm,
	[Description("预热进行阶段")]
	PrewarmWaiting,
	[Description("预热结束阶段，已经运行完毕")]
	PrewarmDone
}
