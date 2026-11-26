using System.Collections.Generic;
using Azur.Gameplay.Dungeon;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通过列表创建场景物件", 0)]
[Category("世界/副本")]
[Description("通过列表创建场景物件")]
public class DungeonCreateWorldObjectByIds : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		FlowOutput _o = AddFlowOutput("Out");
		ValueInput<List<int>> worldObjectIds = AddValueInput<List<int>>("需要创建的列表");
		AddFlowInput("In", (Flow f) =>
		{
			status = Status.Running;
			IDungeonManager dungeonMgr = AzurWorld.DungeonMgr;
			if (dungeonMgr == null)
			{
				status = Status.Error;
				_o.Call(f);
			}
			else if (!dungeonMgr.CreateWorldObjects(worldObjectIds.value))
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
