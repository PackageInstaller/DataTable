using System.ComponentModel;

public enum BLOJDMEHFCC
{
	[Description("初始化")]
	Init,
	[Description("预部署：收到StageStart协议，点击关卡页签进入关卡")]
	Start,
	[Description("开战：收到StageInto协议，预部署完成后正式创建战斗对象")]
	Into,
	[Description("运行中")]
	Running,
	[Description("结束")]
	Finish
}
