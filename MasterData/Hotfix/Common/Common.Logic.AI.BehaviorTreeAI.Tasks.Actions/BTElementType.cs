using System.ComponentModel;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

internal enum BTElementType
{
	[Description("燃烧")]
	Dan_Shao = 1,
	[Description("电导")]
	Dian_Dao,
	[Description("冷凝")]
	Leng_Ning,
	[Description("酸蚀")]
	Suan_Shi,
	[Description("浊刻")]
	Zhuo_Ke
}
