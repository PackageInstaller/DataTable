using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

public enum EShowFlyMsgType
{
	[Name("显示文本", 0)]
	Default,
	[Name("显示Words表文本", 0)]
	UseWorldsTable,
	[Name("使用标记名做格式化参数", 0)]
	ParamUseFilterMarkName
}
