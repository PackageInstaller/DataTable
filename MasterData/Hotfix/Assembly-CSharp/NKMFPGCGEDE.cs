using System.ComponentModel;

public enum NKMFPGCGEDE
{
	[Description("准备阶段，只设置了初始参数")]
	Preparing,
	[Description("等待逻辑阶段，等待逻辑层处理")]
	Wait4Logic,
	[Description("处理阶段，逻辑层回调开始处理")]
	Processing,
	[Description("结束阶段，回调被Ivoke预算结束")]
	Finished,
	[Description("不可用阶段，可能是任意不满足处理的状态")]
	Unusable
}
