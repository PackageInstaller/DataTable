using Azur.Gameplay.Dungeon;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通过id创建场景物件", 0)]
[Category("世界/副本")]
[Description("通过id创建场景物件")]
public class DungeonCreateWorldObjectById : WorldFlowNode
{
	public BBParameter<int> worldObjectId;

	protected override void RegisterPorts()
	{
		FlowOutput _o = AddFlowOutput("Out");
		AddFlowInput("In", (Flow f) =>
		{
			status = Status.Running;
			IDungeonManager dungeonMgr = AzurWorld.DungeonMgr;
			if (dungeonMgr == null)
			{
				status = Status.Error;
				_o.Call(f);
			}
			else if (!dungeonMgr.CreateWorldObject(worldObjectId.GetValue()))
			{
				status = Status.Error;
				_o.Call(f);
			}
			else
			{
				status = Status.Success;
				_o.Call(f);
			}
		});
	}
}
