using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取随机事件信息", 0)]
[Category("世界/随机事件")]
[Description("获取随机事件信息")]
public class RandomEvtGetInfo : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		AddValueOutput("evtId", () => GraphHelper.GetBlackBoardValue<int>(graphBlackboard, "eventId"));
	}
}
