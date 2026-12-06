using System.ComponentModel;

public enum GKCCEBEOHDF
{
	[Description("初始化")]
	Init,
	[Description("记录快照")]
	TakeSnapshot,
	[Description("记录快照完成")]
	TakeSnapshotFinished,
	[Description("恢复快照")]
	RestoreSnapshot,
	[Description("推演中")]
	Estimate,
	[Description("就绪")]
	Finished
}
