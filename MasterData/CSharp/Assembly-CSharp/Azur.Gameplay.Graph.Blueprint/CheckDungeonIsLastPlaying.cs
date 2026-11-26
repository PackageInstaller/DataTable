using Azur.Gameplay.Dungeon;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("判断最后一个副本场景", 0)]
[Category("世界/副本")]
[Description("判断是不是最后一个副本场景")]
public class CheckDungeonIsLastPlaying : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		FlowOutput successOut = AddFlowOutput("SuccessOut");
		FlowOutput failOut = AddFlowOutput("FailOut");
		AddFlowInput("In", (Flow f) =>
		{
			status = Status.Running;
			if (((IDungeonManager)AzurWorld.DungeonMgr).CheckIsLastPlaying())
			{
				successOut.Call(f);
			}
			else
			{
				failOut.Call(f);
			}
			status = Status.Success;
		});
	}
}
